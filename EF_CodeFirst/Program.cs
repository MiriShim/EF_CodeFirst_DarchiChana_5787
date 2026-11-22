using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EF_CodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SylabusDBContext context = new SylabusDBContext();

            context.Database.EnsureCreated();

            Console.WriteLine("Created !");

            //CRUD - create read update delete

            //create:
            Console.WriteLine("Please type new subject name:");
            string sn = Console.ReadLine(); 


            Subject s = new Subject() { Name = sn};
            context.Subjects.Add(s);
            context.SaveChanges();

            //read:
            List<Subject> listOfSubject = context.Subjects.ToList();
            Console.WriteLine($"There are {listOfSubject.Count } in the database");

            SylabusDBContext context2 = new SylabusDBContext();

            //update:
            Subject sUpdated = new Subject() {Id=1, Name = "C#.Net 2026" };
            context2.Subjects.Attach(sUpdated);  
            context2.Entry(sUpdated).State= EntityState.Modified;
            context2.SaveChanges();

            //delete:
            //Subject subjectToDelete = context.Subjects.Find(66 );
            //context.Subjects.Remove(subjectToDelete);
        }

        bool updateSubject(Subject subject)
        {
            try
            {
                // using SylabusDBContext ctx = new SylabusDBContext();
                using (SylabusDBContext ctx = new SylabusDBContext())
                {
                    //update:
                    //Subject sUpdated = new Subject() { Id = 1, Name = "C#.Net 2026" };
                    ctx.Subjects.Attach(subject);
                    ctx.Entry(subject).State = EntityState.Modified;
                    ctx.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message );
                return false;
            }

        }

        List <Subject> GetAllSubjects()
        {
            try
            {
                using SylabusDBContext ctx = new SylabusDBContext();
                //read:
                List<Subject> listOfSubject = ctx.Subjects.Include(a=>a.User ).ToList();
                Console.WriteLine($"There are {listOfSubject.Count} in the database");
                Console.WriteLine( listOfSubject[0].User?.UserName ) ;
                return listOfSubject;   
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return null ;
            }

        }
    }
}
