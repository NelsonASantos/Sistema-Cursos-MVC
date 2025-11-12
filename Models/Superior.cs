
namespace Sistema_de_Cursos_MVC.Models
{
    public class Superior : Curso
    {
        public Superior() { }

        public Superior(string nome, int horas) : base(nome, horas) { }

        public override double CalcularPreco()
        {
            return Horas * 40;
        }
    }
}

