using System;
using System.Collections.Generic;
using System.Linq;
namespace DAL
{
    public class ProjectsDAL
    {
        public List<Projects> GetAll()
        {
            using var ctx = new TestFlowContext();
            return ctx.Projects.ToList();
        }

        public void AddNew(Projects project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            using var ctx = new TestFlowContext();
            ctx.Projects.Add(project);
            ctx.SaveChanges();
        }
    }
}