using System.ComponentModel;
using Domain;

namespace Infrastructure
{
    public class DbContext 
    {
        public List<Student> Students { get; set; } = new List<Student>();
        


    }
}
