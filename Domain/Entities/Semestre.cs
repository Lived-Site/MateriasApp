using System.Globalization;

namespace Domain.Entities
{
    public class Semestre
    {
        public decimal Numero { get; }
        public List<Materia> Materias { get; }

        public string Titulo =>
            $"Semestre {Numero.ToString("0.#", CultureInfo.InvariantCulture)}";

        public Semestre(decimal numero)
        {
            Numero = numero;
            Materias = new List<Materia>();
        }

        public void AgregarMateria(Materia materia)
        {
            Materias.Add(materia);
        }
    }
}