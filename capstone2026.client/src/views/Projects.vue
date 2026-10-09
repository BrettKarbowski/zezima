<template>
	<section class="projects-page">
		<div class="page-heading">
			<div>
				<p class="eyebrow">WORKSPACE</p>
				<h1>Projects</h1>
				<p class="subtitle">Choose a project to open its board and backlog.</p>
			</div>
			<button class="primary-button" type="button" @click="showCreateForm = !showCreateForm">
				{{ showCreateForm ? 'Cancel' : 'New project' }}
			</button>
		</div>

		<form v-if="showCreateForm" class="create-form" @submit.prevent="createProject">
			<label>
				Project name
				<input v-model="name" required maxlength="200" placeholder="e.g. Website redesign" />
			</label>
			<label>
				Description <span class="optional">Optional</span>
				<textarea v-model="description" rows="2" placeholder="What is this project about?" />
			</label>
			<button class="primary-button" type="submit" :disabled="creating">
				{{ creating ? 'Creating...' : 'Create project' }}
			</button>
		</form>

		<p v-if="error" class="error-message" role="alert">{{ error }}</p>

		<div class="table-wrap">
			<table>
				<thead>
					<tr>
						<th scope="col">Project</th>
						<th scope="col">Description</th>
						<th scope="col">Created</th>
						<th scope="col"><span class="sr-only">Open project</span></th>
					</tr>
				</thead>
				<tbody>
					<tr v-if="projectStore.loading">
						<td colspan="4" class="table-message">Loading projects...</td>
					</tr>
					<tr v-else-if="projectStore.projects.length === 0">
						<td colspan="4" class="table-message">No projects yet. Create one to get started.</td>
					</tr>
					<tr v-for="project in projectStore.projects" :key="project.projectId" class="project-row" @click="openProject(project.projectId)">
						<td class="project-name">{{ project.name }}</td>
						<td class="description-cell">{{ project.description || '-' }}</td>
						<td>{{ project.createdAt ? formatDate(project.createdAt) : '-' }}</td>
						<td><button class="open-button" type="button" @click.stop="openProject(project.projectId)">Open <span aria-hidden="true">→</span></button></td>
					</tr>
				</tbody>
			</table>
		</div>
	</section>
</template>

<script setup lang="ts">
	import { onMounted, ref } from 'vue'
	import { useRouter } from 'vue-router'
	import { useProjectStore } from '@/stores/projectStore'

	const router = useRouter()
	const projectStore = useProjectStore()
	const name = ref('')
	const description = ref('')
	const showCreateForm = ref(false)
	const creating = ref(false)
	const error = ref('')

	async function createProject() {
		if (!name.value.trim()) return

		creating.value = true
		error.value = ''
		try {
			await projectStore.createProject(name.value.trim(), description.value.trim())
			name.value = ''
			description.value = ''
			showCreateForm.value = false
		} catch (cause) {
			error.value = cause instanceof Error ? cause.message : 'Failed to create project.'
		} finally {
			creating.value = false
		}
	}

	function openProject(projectId: number) {
		router.push({
			name: 'Board',
			params: { projectId }
		})
	}

	function formatDate(date: string) {
		return new Date(date).toLocaleDateString()
	}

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
	.projects-page {
		max-width: 1180px;
		min-height: calc(100vh - 130px);
		margin: 0 auto;
		padding: 42px 32px 64px;
		color: #eef1f8;
	}

	.page-heading {
		display: flex;
		justify-content: space-between;
		align-items: flex-end;
		gap: 24px;
		margin-bottom: 28px;
	}

	.eyebrow {
		margin: 0 0 8px;
		color: #51cfb2;
		font-size: 11px;
		font-weight: 700;
	}

	h1 { margin: 0; font-size: 30px; }
	.subtitle { margin: 8px 0 0; color: #9aa4c2; }

	.open-button {
		border: 0;
		border-radius: 5px;
		cursor: pointer;
		font: inherit;
		font-weight: 600;
	}

  .primary-button {
    background: linear-gradient(135deg, #8b7cf6, #6f5cf0);
    color: #fff;
    border: none;
    padding: 10px 20px;
    border-radius: 8px;
    font-size: 14px;
    font-weight: 600;
    cursor: pointer;
    box-shadow: 0 4px 14px rgba(139, 124, 246, 0.5);
    transition: all 0.25s ease;
  }
  .primary-button:hover {
    transform: translateY(-2px);
    box-shadow: 0 6px 18px rgba(139, 124, 246, 0.5);
  }

	.primary-button:disabled { cursor: wait; opacity: 0.65; }

	.create-form {
		display: grid;
		grid-template-columns: minmax(180px, 1fr) minmax(240px, 2fr) auto;
		align-items: end;
		gap: 16px;
		padding: 18px 0;
		margin-bottom: 24px;
		border-top: 1px solid #2e3856;
		border-bottom: 1px solid #2e3856;
	}

	label { display: grid; gap: 7px; color: #c5cbe0; font-size: 13px; }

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
	textarea:focus { outline: 2px solid #51cfb2; outline-offset: 1px; }
	textarea { resize: vertical; }
	.optional { color: #818ba8; }
	.error-message { color: #ff8787; }
	.table-wrap { overflow-x: auto; }
	table { width: 100%; border-collapse: collapse; text-align: left; }

	th {
		padding: 12px 14px;
		border-bottom: 1px solid #3b4563;
		color: #9aa4c2;
		font-size: 12px;
		font-weight: 600;
	}

	td { padding: 16px 14px; border-bottom: 1px solid #2e3856; color: #c5cbe0; font-size: 14px; }
	.project-row { cursor: pointer; transition: background-color 140ms ease; }
	.project-row:hover { background: rgba(81, 207, 178, 0.07); }
	.project-name { color: #eef1f8; font-weight: 600; }
	.description-cell { max-width: 460px; }
	.open-button { padding: 6px 8px; background: transparent; color: #51cfb2; }
	.open-button span { margin-left: 5px; }
	.table-message { padding: 32px 14px; color: #9aa4c2; text-align: center; }

	.sr-only {
		position: absolute;
		width: 1px;
		height: 1px;
		overflow: hidden;
		clip: rect(0, 0, 0, 0);
		white-space: nowrap;
	}

	@media (max-width: 700px) {
		.projects-page { padding: 28px 16px 44px; }
		.page-heading { align-items: flex-start; }
		.create-form { grid-template-columns: 1fr; }
		.create-form .primary-button { justify-self: start; }
	}
</style>
