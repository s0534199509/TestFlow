global using Entities;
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
        public Projects? GetById(int id)
        {
            using var ctx = new TestFlowContext();
            return ctx.Projects.FirstOrDefault(p => p.Id == id);
        }
        public void AddNew(Projects project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            using var ctx = new TestFlowContext();
            ctx.Projects.Add(project);
            ctx.SaveChanges();
        }
        public bool Update(Projects project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            using var ctx = new TestFlowContext();
            var existing = ctx.Projects.FirstOrDefault(p => p.Id == project.Id);
            if (existing == null)
                return false;

            existing.Name = project.Name;
            existing.Description = project.Description;

            ctx.SaveChanges();
            return true;
        }
        public bool Delete(int id)
        {
            using var ctx = new TestFlowContext();
            var existing = ctx.Projects.FirstOrDefault(p => p.Id == id);
            if (existing == null)
                return false;

            ctx.Projects.Remove(existing);
            ctx.SaveChanges();
            return true;
        }

    }
}