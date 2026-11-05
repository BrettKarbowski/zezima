import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Project } from '@/models/Project'

const API_BASE_URL = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '')

// Define a Pinia store for managing projects
export const useProjectStore = defineStore('project', () => {
  const projects = ref<Project[]>([])
  const currentProject = ref<Project | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)
  const archivedProjects = ref<Project[]>([])

  // Fetch all projects for the current user
  async function fetchUsersProjects() {
    loading.value = true;

    try {
      const response = await fetch(`${API_BASE_URL}/api/projects`, {
        credentials: 'include'
      });

      if (!response.ok) {
        throw new Error('Failed to load projects.');
      }

      projects.value = await response.json();
    } finally {
      loading.value = false;
    }
  }

  // Fetch a single project by its ID
  async function fetchOneProject(projectId: number) {
    const response = await fetch(`${ API_BASE_URL }/api/projects/${projectId}`, {
      credentials: 'include'
    });

    if (!response.ok) {
      throw new Error('Failed to load project.');
    }

    currentProject.value = await response.json();
  }

  // Create a new project
  async function createProject(name: string, description: string) {
    const response = await fetch(`${API_BASE_URL}/api/projects`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      credentials: 'include',
      body: JSON.stringify({
        name,
        description
      })
    });

    if (!response.ok) {
      const errorText = await response.text();

      throw new Error(
        `Failed to create project: ${response.status} - ${errorText}`
      )
    }

    const project = await response.json();

    projects.value.push(project);
    currentProject.value = project;

    return project;
  }

  // Update a project by its ID
  async function updateProject(projectId: number, name: string, description: string) {
    const response = await fetch(`${API_BASE_URL}/api/projects/${projectId}`, {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json'
      },
      credentials: 'include',
      body: JSON.stringify({ name, description })
    });

    if (!response.ok) {
      throw new Error('Failed to update project');
    }

    const updatedProject = await response.json();

    const index = projects.value.findIndex(project => project.projectId === projectId);

    if (index !== -1) {
      projects.value[index] = updatedProject;
    }

    if (currentProject.value?.projectId === projectId) {
      currentProject.value = updatedProject
    }
  }

  // Archive a project by its ID
  async function archiveProject(projectId: number) {
    const response = await fetch(`${API_BASE_URL}/api/projects/${projectId}/archive`, {
      method: 'DELETE',
      credentials: 'include'
    })

    if (!response.ok) {
      const errorText = await response.text()

      throw new Error(`Failed to archive project: ${response.status} - ${errorText}`)
    }

    projects.value = projects.value.filter(project => project.projectId !== projectId)

    if (currentProject.value?.projectId === projectId) {
      currentProject.value = null
    }
  }

  // Fetch all archived projects for the current user
  async function fetchArchivedProjects() {
    const response = await fetch(`${API_BASE_URL}/api/projects/archived`, {
      credentials: 'include'
    })

    if (!response.ok) {
      const errorText = await response.text()
      throw new Error(`Failed to fetch archived projects: ${response.status} - ${errorText}`)
    }

    archivedProjects.value = await response.json()
  }

  // Restore an archived project by its ID
  async function restoreProject(projectId: number) {
    const response = await fetch(`${API_BASE_URL}/api/projects/${projectId}/restore`, {
      method: 'POST',
      credentials: 'include'
    })

    if (!response.ok) {
      const errorText = await response.text()
      throw new Error(`Failed to restore project: ${response.status} - ${errorText}`)
    }

    const restoredProject: Project = await response.json()

    archivedProjects.value = archivedProjects.value.filter(
      project => project.projectId !== projectId
    )

    const activeIndex = projects.value.findIndex(
      project => project.projectId === projectId
    )

    if (activeIndex === -1) {
      projects.value.push(restoredProject)
    } else {
      projects.value[activeIndex] = restoredProject
    }

    if (currentProject.value?.projectId === projectId) {
      currentProject.value = restoredProject
    }

    return restoredProject
  }

  // Return the state and actions of the store
  return {
    projects,
    currentProject,
    loading,
    error,
    fetchOneProject,
    fetchUsersProjects,
    createProject,
    updateProject,
    archiveProject,
    archivedProjects,
    fetchArchivedProjects,
    restoreProject
  };
});
