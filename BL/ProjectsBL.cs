global using Entities;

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
        public Projects? GetProjectById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Project id must be greater than zero.", nameof(id));
            return _projectsDal.GetById(id);
        }

        public void AddProject(Projects project)
        {
            if (string.IsNullOrWhiteSpace(project.Name))
                throw new ArgumentException("Project name is required.");

            if (project.CreatedAt == default)
                project.CreatedAt = DateTime.Now;

            _projectsDal.AddNew(project);
        }
        public bool UpdateProject(Projects project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            if (project.Id <= 0)
                throw new ArgumentException("Project id must be greater than zero.", nameof(project.Id));

            if (string.IsNullOrWhiteSpace(project.Name))
                throw new ArgumentException("Project name is required.");

            return _projectsDal.Update(project);
        }
        public bool DeleteProject(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Project id must be greater than zero.", nameof(id));

            return _projectsDal.Delete(id);
        }

    }
}