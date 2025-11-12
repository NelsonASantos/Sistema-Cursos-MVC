

namespace Sistema_de_Cursos_MVC.Models
{
    public class Tecnico : Curso
    {
        public Tecnico() { }

        public Tecnico(string nomeConstrutor, int horasConstrutor) : base(nomeConstrutor, horasConstrutor) { }

         // Sobrescreve o método CalcularPreco
        public override double CalcularPreco()

        {
            return Horas * 20; // valor por hora
        }
       
    }
    
}