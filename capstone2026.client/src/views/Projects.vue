<template>
	<section class="projects-page">
		<div class="page-heading">
			<div>
				<p class="eyebrow">WORKSPACE</p>
				<h1>Projects</h1>
				<p class="subtitle">Choose a project to open its board and backlog.</p>
			</div>
		</div>

		<p v-if="error" class="error-message" role="alert">{{ error }}</p>

		<form class="quick-add-project" @submit.prevent="createProject">
			<input v-model="name"
						 type="text"
						 maxlength="200"
						 placeholder="+ Add a project..."
						 aria-label="New project name"
						 required />
			<button type="submit" :disabled="creating || !name.trim()">
				{{ creating ? 'Adding...' : 'Add project' }}
			</button>
		</form>

		<div class="table-wrap">
			<table>
				<thead>
					<tr>
						<th scope="col">Project</th>
						<!--<th scope="col">Description</th>
					<th scope="col">Created</th>-->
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
						<!--<td class="description-cell">{{ project.description || '-' }}</td>
					<td>{{ project.createdAt ? formatDate(project.createdAt) : '-' }}</td>-->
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
	const creating = ref(false)
	const error = ref('')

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
	.error-message {
		color: #ff8787;
	}
	.table-wrap {
		overflow-x: auto;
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
    transition: background-color 140ms ease;
  }
	.project-row:hover {
		background: rgba(81, 207, 178, 0.07);
	}

	.project-row td:last-child {
		border-left: none;
		border-radius: 0 8px 8px 0;
	}
	.project-name {
		color: #eef1f8;
		font-weight: 600;
		border-right: none;
		border-radius: 8px 0 0 8px;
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
	.table-message {
		padding: 32px 14px;
		color: #9aa4c2;
		text-align: center;
	}

	.sr-only {
		position: absolute;
		width: 1px;
		height: 1px;
		overflow: hidden;
		clip: rect(0, 0, 0, 0);
		white-space: nowrap;
	}

	.quick-add-project {
		display: flex;
		align-items: center;
		gap: 8px;
		width: min(100%, 380px);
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

	@media (max-width: 700px) {
		.projects-page { padding: 28px 16px 44px; }
		.page-heading { align-items: flex-start; }
		.create-form { grid-template-columns: 1fr; }
		.create-form .primary-button { justify-self: start; }
	}
</style>
