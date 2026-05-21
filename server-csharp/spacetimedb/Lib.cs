using SpacetimeDB;

public static partial class Module
{
    [Table(Name = "config", Public = true)]
    public partial struct Config
    {
        [PrimaryKey]
        public string Id;
        public string world_size;
    }
    
    [Table(Name = "entity", Public = true)]
    public partial struct Entity
    {
        [PrimaryKey, AutoInc]
        public uint entity_id;
        public DbVector2 position;
        public uint mass;
    }

    [Table(Name = "circle", Public = true)]
    public partial struct Circle
    {
        [PrimaryKey]
        public uint entity_id;
        [SpacetimeDB.Index.BTree]
        public uint player_id; //player id who owns the circle
        public DbVector2 direction; //direction of the circle   
        public float speed; //speed of the circle
        public ulong last_split_time; //timestamp of last split
    }

    [Table(Name = "Food", Public = true)]
    public partial struct Food
    {
        [PrimaryKey]//primary key for the food
        public uint entity_id;
    }

    [Table(Name = "player", Public = true)]
    public partial struct Player
    {
        [PrimaryKey]//primary key for the player
        public Identity identity;
        [Unique,AutoInc]//unique id for the player
        public uint player_id;
        public ulong name;
    }

    [SpacetimeDB.Type]//this shit is type
    public partial struct DbVector2
    {
        public float x;
        public float y;
        public DbVector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }

    [Reducer(ReducerKind.ClientConnected)]
    public static void Connect(ReducerContext ctx)
    {
        Log.Info($"{ctx.Sender} just connected!");
    }

}


