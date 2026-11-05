<template>
  <section class="projects-page">
    <div class="page-heading">
      <div>
        <p class="eyebrow">WORKSPACE</p>
        <h1>Archived Projects</h1>
        <p class="subtitle">Manage your archived projects here.</p>
      </div>

      <router-link to="/projects" class="back-link">
        Back to Projects
      </router-link>
    </div>

    <p v-if="error" class="error-message" role="alert">
      {{ error }}
    </p>

    <div class="table-wrap">
      <table>
        <thead>
          <tr>
            <th scope="col">Project Name</th>
            <th scope="col"><span class="sr-only">Open project</span></th>
          </tr>
        </thead>

        <tbody>
          <tr v-if="loading">
            <td colspan="3" class="table-message">
              No archived projects.
            </td>
          </tr>

          <tr v-for="project in projectStore.archivedProjects"
              :key="project.projectId"
              class="project-row">

            <td>
              <div class="project-name">
                {{ project.name }}
              </div>
            </td>

            <td class="project-actions">
              <button class="restore-button"
                      type="button"
                      :disabled="restoringId === project.projectId"
                      @click="restoreProject(project)">
                {{restoringId === project.projectId ? 'Restoring...' : 'Restore Project' }}
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>

<script setup lang="ts">
  import { onMounted, ref } from 'vue'
  import { useProjectStore } from '@/stores/projectStore'
  import type { Project } from '@/models/Project'
  import '@/assets/projects.css'

  const projectStore = useProjectStore()
  const loading = ref(false)
  const restoringId = ref<number | null>(null)
  const error = ref('')

  // Format a date string to a more readable format
  function formatDate(date: string) {
    return new Date(date).toLocaleDateString()
  }

  // Load archived projects from the store
  async function loadArchivedProjects() {
    loading.value = true
    error.value = ''

    try {
      await projectStore.fetchArchivedProjects()
    } catch (cause) {
      error.value = cause instanceof Error ? cause.message : 'Failed to load archived projects.'
    } finally {
      loading.value = false
    }
  }

  // Restore a project from the archived list
  async function restoreProject(project: Project) {
    if (restoringId.value !== null) {
      return
    }

    restoringId.value = project.projectId
    error.value = ''

    try {
      await projectStore.restoreProject(project.projectId)
    } catch (cause) {
      error.value = cause instanceof Error ? cause.message : 'Failed to restore project.'
    } finally {
      restoringId.value = null
    }
  }

  onMounted(loadArchivedProjects)
</script>

<style scoped>
  .restore-button {
    border: 1px solid #51cfb2;
    background: transparent;
    color: #51cfb2;
    border-radius: 6px;
    padding: 8px 12px;
    cursor: pointer;
  }

  .restore-button:hover:not(:disabled) {
    background: #51cfb2;
    color: #10201c;
  }

  .restore-button:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }
</style>
