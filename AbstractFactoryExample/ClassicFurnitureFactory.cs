namespace AbstractFactoryLab
{
    public class ClassicFurnitureFactory : IFurnitureFactory
    {
        public IChair CreateChair() => new ClassicChair();
        public ISofa CreateSofa() => new ClassicSofa();
        public ITable CreateTable() => new ClassicTable();
    }
}
