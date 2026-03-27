namespace D11416214_H4_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Console.WriteLine(Student.StdCount());

           Student jeo=new Student(1234,"AAAA",92,88);
           Console.WriteLine(Student.StdCount());

           Student mary= new Student(1234, "AAAA", 92, 88);
           Console.WriteLine(Student.StdCount());

           Console.WriteLine(jeo.GetStudent());

        }
    }
}
