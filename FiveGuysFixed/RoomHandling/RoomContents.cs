using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using FiveGuysFixed.Blocks;
using FiveGuysFixed.Common;
using FiveGuysFixed.Enemies;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.Items;
using FiveGuysFixed.Projectiles;
using FiveGuysFixed.Weapons___Items;
using Microsoft.Xna.Framework;

namespace FiveGuysFixed.RoomHandling
{
    public class RoomContents
    {
        private static readonly Random rnd = new Random();
        private static readonly Regex DoorType = new Regex("^(Top|Bottom|Left|Right)Door(Open|Close|Locked)$");

        public List<IBlock> Blocks { get; private set; }
        public List<IEnemy> Enemies { get; private set; }
        public List<IItem> Items { get; set; }
        public List<IProjectile> Projectiles { get; set; }

        public Dictionary<Dir, int> Neighbors;

        // each enemy's / item's position in the level file, so a save can list which ones are gone
        public readonly Dictionary<object, int> SpawnIndex = new(ReferenceEqualityComparer.Instance);
        public readonly List<int> EnemySpawns = new(), ItemSpawns = new(); // every index loaded from the file

        // boss rooms (shutters="true" in the XML): the doors shut behind Link until every enemy is beaten
        public bool HasShutters;
        private bool shuttersArmed; // only after Link has walked clear of the doorway he came in through
        public bool ShuttersClosed => HasShutters && shuttersArmed && Enemies.Count > 0;

        private Dictionary<string, Func<int, int, IItem>> ItemMap = new()
        {
            { "BluePotion", (x, y) => new BluePotion(GameState.contentLoader.bluePotionTexture, x, y) },
            { "Bomb",       (x, y) => new Bomb(GameState.contentLoader.bombTexture, x, y) },
            { "Food",       (x, y) => new Food(GameState.contentLoader.foodTexture, x, y) },
            { "GreenRupee", (x, y) => new GreenRupee(GameState.contentLoader.rupeeTexture, x, y) },
            { "RedPotion",  (x, y) => new RedPotion(GameState.contentLoader.redPotionTexture, x, y) },
            { "RedRupee",   (x, y) => new RedRupee(GameState.contentLoader.rupeeTexture, x, y) },
            { "Triforce",   (x, y) => new Triforce(GameState.contentLoader.triforceTexture, x, y) },
            { "WoodSword",  (x, y) => new WoodSword(GameState.contentLoader.swordTexture, x, y) },
            { "WhiteSword", (x, y) => new WhiteSword(GameState.contentLoader.swordTexture, x, y) },
            { "Key",        (x, y) => new Key(GameState.contentLoader.HudTexture, x, y) },
            { "Heart",      (x, y) => new Heart(GameState.contentLoader.HudTexture, x, y) },
        };

        private Dictionary<string, Func<int, int, IBlock>> BlockMap = new()
        {
            { "Wall",             (x, y) => new Wall(GameState.contentLoader.blockTexture, x, y) },
            { "Floor",            (x, y) => new Floor(GameState.contentLoader.blockTexture, x, y) },
            { "ClearBlock",       (x, y) => new ClearBlock(GameState.contentLoader.blockTexture, x, y) },
            { "BlueBlock",        (x, y) => new BlueBlock(GameState.contentLoader.blockTexture, x, y) },
            { "GreenBlock",       (x, y) => new GreenBlock(GameState.contentLoader.greenBlockTexture, x, y) },
            { "TreeBlock",        (x, y) => new TreeBlock(GameState.contentLoader.treeBlockTexture, x, y) },
            { "WhiteBlock",       (x, y) => new WhiteBlock(GameState.contentLoader.whiteBlockTexture, x, y) },
            { "YellowBlock",      (x, y) => new YellowBlock(GameState.contentLoader.yellowBlockTexture, x, y) }
        };

        public RoomContents()
        {
            Blocks = new List<IBlock>();
            Enemies = new List<IEnemy>();
            Items = new List<IItem>();
            Projectiles = new List<IProjectile>();
        }

        public RoomContents(XmlNode roomNode, Dictionary<Dir, int> neighbors) : this()
        {
            Neighbors = neighbors;
            HasShutters = roomNode.Attributes["shutters"]?.Value == "true";

            LoadItems(roomNode.SelectNodes("Objects/Item"));
            LoadBlocks(roomNode.SelectNodes("Objects/Block"));
            LoadEnemies(roomNode.SelectNodes("Objects/Enemy"));
        }

        // called when Link enters; shutters wait until he steps out of the doorway
        public void OnEnter() => shuttersArmed = false;

        public void UpdateShutters(Rectangle playerBox)
        {
            if (HasShutters && !shuttersArmed && !Blocks.OfType<Door>().Any(d => d.Area.Intersects(playerBox)))
                shuttersArmed = true;
        }

        private void LoadItems(XmlNodeList itemNodes)
        {
            for (int i = 0; i < itemNodes.Count; i++)
            {
                XmlNode itemNode = itemNodes[i];
                string type = itemNode.Attributes["type"].Value;
                int x = int.Parse(itemNode.Attributes["x"].Value);
                int y = int.Parse(itemNode.Attributes["y"].Value);

                if (ItemMap.TryGetValue(type, out var createItem))
                {
                    var item = createItem(x, y);
                    Items.Add(item);
                    SpawnIndex[item] = i;
                    ItemSpawns.Add(i);
                }
            }
        }

        private void LoadBlocks(XmlNodeList blockNodes)
        {
            foreach (XmlNode blockNode in blockNodes)
            {
                string type = blockNode.Attributes["type"].Value;
                int x = int.Parse(blockNode.Attributes["x"].Value);
                int y = int.Parse(blockNode.Attributes["y"].Value);

                var door = DoorType.Match(type);
                if (door.Success)
                {
                    Dir side = door.Groups[1].Value switch { "Top" => Dir.UP, "Bottom" => Dir.DOWN, "Left" => Dir.LEFT, _ => Dir.RIGHT };
                    DoorState state = door.Groups[2].Value switch { "Open" => DoorState.Open, "Locked" => DoorState.Locked, _ => DoorState.Wall };
                    Blocks.Add(new Door(GameState.contentLoader.blockTexture, x, y, side, state, this));
                }
                else if (BlockMap.TryGetValue(type, out var createBlock))
                {
                    Blocks.Add(createBlock(x, y));
                }
            }
        }

        private void LoadEnemies(XmlNodeList enemyNodes)
        {
            for (int i = 0; i < enemyNodes.Count; i++)
            {
                XmlNode enemyNode = enemyNodes[i];
                string type = enemyNode.Attributes["type"].Value;
                int x = int.Parse(enemyNode.Attributes["x"].Value);
                int y = int.Parse(enemyNode.Attributes["y"].Value);
                var position = new Vector2(x, y);
                var tex = GameState.contentLoader.enemyTexture;

                IEnemy enemy = type switch
                {
                    "Aquamentus" => NewAquamentus(position, Projectiles),
                    "Gel" => new Gel(position, tex),
                    "Goriya" => new Goriya(position, tex, GameState.contentLoader.weaponTexture, Projectiles),
                    "Keese" => new Keese(position, tex),
                    "Moblin" => new Moblin(position, tex),
                    "Octorok" => new Octorok(position, tex),
                    "Stalfos" => new Stalfos(position, tex),
                    "Tektike" => new Tektike(position, tex),
                    _ => null,
                };
                if (enemy != null)
                {
                    Enemies.Add(enemy);
                    SpawnIndex[enemy] = i;
                    EnemySpawns.Add(i);
                }
            }
        }

        // the one place an Aquamentus is built, so XML bosses and Hell-mode bosses look the same
        public static Aquamentus NewAquamentus(Vector2 position, List<IProjectile> projectiles)
        {
            return new Aquamentus(
                position,
                new EnemySprite(GameState.contentLoader.BossTexture, 0, 0, 32, 32, 2),
                new EnemySprite(GameState.contentLoader.BossTexture, 32, 0, 32, 32, 2),
                projectiles);
        }

        // what a beaten enemy leaves behind: 35% green rupee, 10% red rupee, 15% heart, 40% nothing
        public static void DropLoot(RoomContents room, Vector2 at)
        {
            var loader = GameState.contentLoader;
            double roll = rnd.NextDouble();
            Item drop = roll < 0.35 ? new GreenRupee(loader.rupeeTexture, 0, 0)
                : roll < 0.45 ? new RedRupee(loader.rupeeTexture, 0, 0)
                : roll < 0.60 ? new Heart(loader.HudTexture, 0, 0)
                : null;
            if (drop == null) return;
            drop.PlaceAt(at);
            room.Items.Add(drop);
        }

        public void Clear()
        {
            Blocks.Clear();
            Enemies.Clear();
            Items.Clear();
            Projectiles.Clear();
        }
    }
}
