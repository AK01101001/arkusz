namespace arkusz
{
    public class Creature
    {
        public string Name { get; set; }
        public Element element { get; set; }
        public Class CClass {  get; set; }
        public bool HumanLike { get; set; }
        public DateTime TimeSpotted { get; set; }
        public int TimeKnownDays
        {            
            get
            { 
                return (int) (DateTime.Today - TimeSpotted).TotalDays;
            }         
             private set; }

        public enum Element
        {
            spectro,
            glacio,
            fusion,
            havoc,
            aero,
            electro
        }
        public enum Class
        {
            common,
            elite,
            overlord,
            calamity,
            threnodian
        }


        public override string? ToString()
        {
            return base.ToString();
        }

        public Creature(string name, Element element, Class cClass, bool humanLike, DateTime timeSpotted) : this(name, element, cClass, humanLike)
        {
            TimeSpotted = timeSpotted;
        }

        public Creature(Creature creature)
        {
            Name = creature.Name;
            this.element = creature.element;
            this.CClass = creature.CClass;
            HumanLike = creature.HumanLike;
            this.TimeSpotted = creature.TimeSpotted;
        }

        public Creature(string name, Element element, Class cClass, bool humanLike)
        {
            Name = name;
            this.element = element;
            CClass = cClass;
            HumanLike = humanLike;
        }
    }
}
