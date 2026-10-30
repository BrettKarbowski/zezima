import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Project } from '@/models/Project'

const API_BASE_URL = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '')

export const useProjectStore = defineStore('project', () => {
  const projects = ref<Project[]>([])
  const currentProject = ref<Project | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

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

  async function fetchOneProject(projectId: number) {
    const response = await fetch(`${ API_BASE_URL }/api/projects/${projectId}`, {
      credentials: 'include'
    });

    if (!response.ok) {
      throw new Error('Failed to load project.');
    }

    currentProject.value = await response.json();
  }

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
      const errorText = await response.text();

      console.error('Update project failed:', {
        status: response.status,
        response: errorText
      });

      throw new Error(
        `Failed to update project: ${response.status} - ${errorText}`
      );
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

  return {
    projects,
    currentProject,
    loading,
    error,
    fetchOneProject,
    fetchUsersProjects,
    createProject,
    updateProject
  };
});
