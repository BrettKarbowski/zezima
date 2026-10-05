import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Project } from '@/models/Project'

export const useProjectStore = defineStore('project', () => {
  const projects = ref<Project[]>([])
  const currentProject = ref<Project | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function fetchUsersProjects() {
    loading.value = true;

    try {
      const response = await fetch('/api/projects', {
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
    const response = await fetch(`/api/projects/${projectId}`, {
      credentials: 'include'
    });

    if (!response.ok) {
      throw new Error('Failed to load project.');
    }

    currentProject.value = await response.json();
  }

  async function createProject(name: string, description: string) {
    const response = await fetch('/api/projects', {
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

  return {
    projects,
    currentProject,
    loading,
    error,
    fetchOneProject,
    fetchUsersProjects,
    createProject
  };
});
