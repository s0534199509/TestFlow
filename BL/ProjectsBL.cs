using DAL;
using System;
using System.Collections.Generic;

namespace BL
{
    public class ProjectsBL
    {
        private readonly ProjectsDAL _projectsDal = new ProjectsDAL();

        public List<Projects> GetProjects()
        {
            return _projectsDal.GetAll();
        }

        public void AddProject(Projects project)
        {
            if (string.IsNullOrWhiteSpace(project.Name))
                throw new ArgumentException("Project name is required.");

            if (project.CreatedAt == default)
                project.CreatedAt = DateTime.Now;

            _projectsDal.AddNew(project);
        }
    }
}