<template>
	<section class="projects-page">
		<div class="page-heading">
			<div>
				<h1>Projects</h1>
				<p class="subtitle">Choose a project to open its board and backlog.</p>
			</div>

			<router-link to="/projects/archived"
									 class="archived-projects-link">

				<v-icon icon="mdi-archive-eye" />
			</router-link>
		</div>

		<p v-if="error"
			 class="error-message"
			 role="alert">

		{{ error }}
		</p>

		<form class="quick-add-project" @submit.prevent="createProject">
			<input v-model="name"
						 type="text"
						 maxlength="200"
						 placeholder="+ Add a project..."
						 aria-label="New project name"
						 required />

			<button type="submit"
							:disabled="creating || !name.trim()">

				{{ creating ? 'Adding...' : 'Add project' }}
			</button>
		</form>

		<div class="table-wrap">
			<table>
				<thead>
					<tr>
						<th scope="col">Project</th>
						<th scope="col"><span class="sr-only">Open project</span></th>
					</tr>
				</thead>
				<tbody>
					<tr v-if="projectStore.loading">
						<td colspan="4"
								class="table-message">

						Loading projects...
						</td>
					</tr>

					<tr v-else-if="projectStore.projects.length === 0">
						<td colspan="4"
								class="table-message">

						No projects yet. Create one to get started.
						</td>
					</tr>

					<tr v-for="project in projectStore.projects"
							:key="project.projectId"
							class="project-row"
							@click="openProject(project.projectId)">

						<td class="project-name">{{ project.name }}</td>

						<td class="project-actions">
							<button
											class="edit-button"
											type="button"
											@click.stop="openEditDialog(project)"
											>
								<v-icon icon="mdi-text-box-edit" />
							</button>

							<button
											class="archive-button"
											type="button"
											@click.stop="archiveProject(project)"
											>
								<v-icon icon="mdi-archive" />
							</button>

							<button
											class="open-button open-mobile"
											type="button"
											@click.stop="openProject(project.projectId)"
											>

								Open <span aria-hidden="true">→</span>

							</button>
						</td>
					</tr>
				</tbody>
			</table>
		</div>

		<div
				 v-if="showEditDialog"
				 class="dialog-overlay"
				 @click.self="showEditDialog = false"
				 >
			<div
					 class="edit-dialog"
					 role="dialog"
					 aria-modal="true"
					 aria-labelledby="edit-dialog-title"
					 >
				<h2 id="edit-dialog-title">Edit Project</h2>
				<p class="subtitle">Update your project's information</p>

				<form @submit.prevent="saveProjectChanges">
					<div class="form-group">
						<label for="edit-project-name">
							Project Name
						</label>

						<input
									 id="edit-project-name"
									 v-model="editName"
									 type="text"
									 maxlength="100"
									 required
						/>
					</div>

					<div class="form-group">
						<label for="edit-project-description">
							Description
						</label>

						<textarea
											id="edit-project-description"
											v-model="editDescription"
											rows="4"
											></textarea>
					</div>

					<div class="dialog-actions">
						<button
										type="button"
										class="cancel-button"
										@click="showEditDialog = false"
										:disabled="updating"
										>
							Cancel
						</button>

						<button
										type="submit"
										class="save-button"
										:disabled="updating || !editName.trim()"
										>
							{{ updating ? 'Saving...' : 'Save Changes'}}
						</button>
					</div>
				</form>
			</div>
		</div>

	</section>
</template>

<script setup lang="ts">
	import { onMounted, ref } from 'vue'
	import { useRouter } from 'vue-router'
	import { useProjectStore } from '@/stores/projectStore'
	import type { Project } from '@/models/Project'
	import '@/assets/projects.css'

	const router = useRouter()
	const projectStore = useProjectStore()
	const name = ref('')
	const description = ref('')
	const creating = ref(false)
	const error = ref('')

	const showEditDialog = ref(false)
	const selectedProject = ref<Project | null>(null)
	const editName = ref('')
	const editDescription = ref('')
	const updating = ref(false)

	// Create a new project with the provided name and description
	async function createProject() {
		if (!name.value.trim() || creating.value) return

		creating.value = true
		error.value = ''

		try {
			await projectStore.createProject(name.value.trim(), description.value.trim())
			name.value = ''
		} catch (cause) {
			error.value = cause instanceof Error ? cause.message : 'Failed to create project.'
		} finally {
			creating.value = false
		}
	}

	// Navigate to the board view for a specific project
	function openProject(projectId: number) {
		router.push({
			name: 'Board',
			params: { projectId }
		})
	}

	// Format a date string into a more readable format
	function formatDate(date: string) {
		return new Date(date).toLocaleDateString()
	}

	// Open the edit dialog for a specific project
	function openEditDialog(project: Project) {
		selectedProject.value = project
		editName.value = project.name
		editDescription.value = project.description ?? ''
		error.value = ''
		showEditDialog.value = true
	}

	// Save changes to the selected project
	async function saveProjectChanges() {
		if (!selectedProject.value || updating.value){
			return
		}

		if (!editName.value.trim()){
			error.value = 'Project name cannot be empty.'
			return
		}

		updating.value = true
		error.value = ''

		try {
			await projectStore.updateProject(
				selectedProject.value.projectId,
				editName.value.trim(),
				editDescription.value.trim()
			)

			showEditDialog.value = false
			selectedProject.value = null
		} catch (cause){
			error.value = cause instanceof Error ? cause.message : 'Failed to update project.'
		} finally {
			updating.value = false
		}
	}

	// Archive a project with confirmation
	async function archiveProject(project: Project) {
		const confirmed = window.confirm(`Are you sure you want to archive "${project.name}"?`)

		if (!confirmed){
			return
		}

		error.value = ''
		try {
			await projectStore.archiveProject(project.projectId)
		} catch (cause){
			error.value = cause instanceof Error ? cause.message : 'Failed to archive project.'
		}
	}

	// Fetch the user's projects when the component is mounted
	onMounted(async () => {
		error.value = ''
		try {
			await projectStore.fetchUsersProjects()
		} catch (cause) {
			error.value = cause instanceof Error ? cause.message : 'Failed to load projects.'
		}
	})
</script>

<style scoped>
	h1 {
		margin: 0;
		font-size: 30px;
	}

	.open-button {
		border: 0;
		border-radius: 5px;
		cursor: pointer;
		font: inherit;
		font-weight: 600;
	}

	label {
		display: grid;
		gap: 7px;
		color: #c5cbe0;
		font-size: 13px;
	}

	input,
	textarea {
		box-sizing: border-box;
		width: 100%;
		border: 1px solid #3b4563;
		border-radius: 4px;
		padding: 10px 11px;
		background: #161c2c;
		color: #eef1f8;
		font: inherit;
	}

	input:focus,
	textarea:focus {
		outline: 2px solid #51cfb2;
		outline-offset: 1px;
	}
	textarea {
		resize: vertical;
	}
	.optional {
		color: #818ba8;
	}

  table {
    width: 100%;
    border-collapse: separate;
		border-spacing: 0 8px;
    text-align: left;
  }

  th {
    padding: 12px 14px;
    border-bottom: 1px solid #3b4563;
    color: #9aa4c2;
    font-size: 12px;
    font-weight: 600;
  }

  td {
    padding: 16px 14px;
		border: 1px solid #2e3856;
		background: #1a2136;
    color: #c5cbe0;
    font-size: 14px;
  }
  .project-row {
    cursor: pointer;
  }

	.project-name {
				width: 75%;
				max-width: 0;
				white-space: nowrap;
				overflow: hidden;
				text-overflow: ellipsis;
				border-radius: 8px 0 0 8px;
				border-right: none;
	}

	.description-cell {
		max-width: 460px;
	}
	.open-button {
		padding: 6px 8px;
		background: transparent;
		color: #51cfb2;
	}
	.open-button span {
		margin-left: 5px;
	}

	.quick-add-project {
		display: flex;
		align-items: center;
		gap: 8px;
		width: 100%;
	}
	.quick-add-project input {
		flex: 1;
		min-width: 0;
		padding: 10px 12px;
		border: 1px solid #3b4563;
		border-radius: 8px;
		background: #161c2c;
		color: #eef1f8;
		font: inherit;
		transition: border-color 0.2s ease;
	}
	.quick-add-project input::placeholder {
		color: #818ba8;
	}
	.quick-add-project input:focus {
		outline: none;
		border-color: #51cfb2;
	}
  
  .quick-add-project button {
    flex-shrink: 0;
    padding: 10px 12px;
    border: 1px solid #3b4563;
    border-radius: 8px;
    background: #202941;
    color: #51cfb2;
    font: inherit;
    font-size: 13px;
    font-weight: 600;
    cursor: pointer;
  }
	.quick-add-project button:hover:not(:disabled) {
		background: #2a3652;
	}
	.quick-add-project button:disabled {
		opacity: 0.5;
		cursor: not-allowed;
	}

	/* Project actions */
  .edit-button,
  .archive-button {
    padding: 6px 8px;
    border: 0;
    border-radius: 5px;
    background: transparent;
    color: #9aa4c2;
    font: inherit;
    font-weight: 600;
    cursor: pointer;
    transition: color 140ms ease;
  }

    .edit-button:hover,
    .archive-button:hover {
      color: #51cfb2;
    }

  /* Dialog overlay */
  .dialog-overlay {
    position: fixed;
    inset: 0;
    z-index: 1000;
    display: flex;
    justify-content: center;
    align-items: center;
    padding: 20px;
    background: rgba(5, 9, 19, 0.78);
    backdrop-filter: blur(4px);
  }

  /* Dialog */
  .edit-dialog {
    width: 100%;
    max-width: 460px;
    padding: 28px;
    border: 1px solid #3b4563;
    border-radius: 12px;
    background: #1a2136;
    color: #eef1f8;
    box-shadow: 0 18px 50px rgba(0, 0, 0, 0.4);
    animation: dialog-appear 160ms ease-out;
  }

    .edit-dialog h2 {
      margin: 0;
      color: #eef1f8;
      font-size: 21px;
      font-weight: 650;
    }

    .edit-dialog .subtitle {
      margin: 8px 0 24px;
      color: #9aa4c2;
      font-size: 13px;
    }

  /* Form */
  .edit-form {
    display: flex;
    flex-direction: column;
    gap: 18px;
  }

  .form-group {
    display: grid;
    gap: 7px;
  }

    .form-group input,
    .form-group textarea {
      box-sizing: border-box;
      width: 100%;
      border: 1px solid #3b4563;
      border-radius: 6px;
      padding: 11px 12px;
      background: #161c2c;
      color: #eef1f8;
      font: inherit;
      font-size: 14px;
      transition: border-color 140ms ease;
    }

      .form-group input:focus,
      .form-group textarea:focus {
        outline: none;
        border-color: #51cfb2;
      }

    .form-group textarea {
      min-height: 100px;
      resize: vertical;
    }

      .form-group input::placeholder,
      .form-group textarea::placeholder {
        color: #818ba8;
      }

  /* Dialog buttons */
  .dialog-actions {
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    margin-top: 8px;
  }

  .cancel-button,
  .save-button {
    padding: 10px 15px;
    border-radius: 7px;
    font: inherit;
    font-size: 13px;
    font-weight: 600;
    cursor: pointer;
    transition: background 140ms ease, border-color 140ms ease;
  }

  .cancel-button {
    border: 1px solid #3b4563;
    background: #202941;
    color: #c5cbe0;
  }

    .cancel-button:hover:not(:disabled) {
      background: #2a3652;
    }

  .save-button {
    border: 1px solid #51cfb2;
    background: #51cfb2;
    color: #101a26;
  }

    .save-button:hover:not(:disabled) {
      background: #6ce0c5;
      border-color: #6ce0c5;
    }

    .save-button:disabled,
    .cancel-button:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }

  /* Animation */
  @keyframes dialog-appear {
    from {
      opacity: 0;
      transform: translateY(8px) scale(0.98);
    }

    to {
      opacity: 1;
      transform: translateY(0) scale(1);
    }
  }

	@media (max-width: 700px) {
		.create-form { grid-template-columns: 1fr; }
		.create-form .primary-button { justify-self: start; }
				.open-mobile{
										display: none;
				}
	}

  @media (max-width: 500px) {
    .edit-dialog {
      padding: 22px;
    }

    .dialog-actions {
      flex-direction: column-reverse;
    }

    .cancel-button,
    .save-button {
      width: 100%;
    }
  }
</style>
