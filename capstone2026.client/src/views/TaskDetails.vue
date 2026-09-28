<template>
  <div class="task-page">

    <!-- Header -->
    <header class="task-header">
      <div class="header-inner">

        <v-btn variant="text"
               prepend-icon="mdi-arrow-left"
               @click="goBack">
          Back to Backlog
        </v-btn>

        <div class="task-header-actions">
          <v-btn v-if="!isEditing"
                 variant="outlined"
                 prepend-icon="mdi-pencil"
                 @click="startEditing">
            Edit
          </v-btn>

          <v-btn v-if="isEditing"
                 variant="text"
                 @click="cancelEditing">
            Cancel
          </v-btn>

          <v-btn v-if="isEditing"
                 color="primary"
                 prepend-icon="mdi-content-save"
                 @click="saveTask">
            Save
          </v-btn>
        </div>

      </div>
    </header>

    <v-container class="task-container">

      <!-- Loading -->
      <div v-if="loading"
           class="loading-state">
        <v-progress-circular indeterminate
                             color="primary"
                             size="40" />

        <p>Loading task...</p>
      </div>

      <!-- Task -->
      <template v-else-if="task">

        <!-- Task heading -->
        <div class="task-heading">

          <div class="task-number">
            #{{ task.taskId }}
          </div>

          <div v-if="!isEditing"
               class="task-title">
            {{ task.title }}
          </div>

          <v-text-field v-else
                        v-model="editTitle"
                        label="Task title"
                        variant="outlined"
                        density="comfortable"
                        hide-details
                        maxlength="200" />

          <div class="task-meta">

            <span>
              Created {{ formatDate(task.createdAt) }}
            </span>

            <span>•</span>

            <span>
              Updated {{ formatDate(task.lastUpdatedAt) }}
            </span>

          </div>

        </div>

        <v-divider class="heading-divider" />

        <v-row>

          <!-- Main content -->
          <v-col cols="12"
                 md="8">

            <!-- Description -->
            <section class="task-section">

              <div class="section-heading">
                <h2>Description</h2>
              </div>

              <div v-if="!isEditing"
                   class="description-content">

                <p v-if="task.description">
                  {{ task.description }}
                </p>

                <p v-else
                   class="empty-text">
                  No description provided.
                </p>

              </div>

              <v-textarea v-else
                          v-model="editDescription"
                          label="Description"
                          variant="outlined"
                          rows="8"
                          auto-grow
                          hide-details />

            </section>

            <!-- Attachments -->
            <section class="task-section">

              <div class="section-heading">
                <h2>Attachments</h2>

                <v-btn variant="outlined"
                       size="small"
                       prepend-icon="mdi-paperclip"
                       @click="triggerFileInput">
                  Attach
                </v-btn>

                <input ref="fileInput"
                       type="file"
                       hidden
                       multiple
                       @change="handleFiles" />
              </div>

              <div v-if="attachments.length"
                   class="attachments">

                <div v-for="attachment in attachments"
                     :key="attachment.attachmentId"
                     class="attachment">

                  <v-icon icon="mdi-file-outline"
                          size="24" />

                  <div class="attachment-info">

                    <div class="attachment-name">
                      {{ attachment.fileName }}
                    </div>

                    <div class="attachment-meta">
                      {{ formatFileSize(attachment.fileSize) }}
                    </div>

                  </div>

                  <v-btn icon="mdi-delete-outline"
                         variant="text"
                         size="small"
                         @click="removeAttachment(attachment.attachmentId)" />

                </div>

              </div>

              <div v-else
                   class="empty-box">

                <v-icon icon="mdi-paperclip"
                        size="32" />

                <p>No attachments</p>

                <span>
                  Attach files related to this task.
                </span>

              </div>

            </section>

            <!-- Comments -->
            <section class="task-section">

              <div class="section-heading">
                <h2>
                  Comments
                  <span class="comment-count">
                    {{ comments.length }}
                  </span>
                </h2>
              </div>

              <!-- Existing comments -->
              <div v-if="comments.length"
                   class="comments">

                <div v-for="comment in rootComments"
                     :key="comment.commentId">

                  <CommentItem :comment="comment"
                               :comments="comments"
                               @reply="startReply" />

                </div>

              </div>

              <div v-else
                   class="empty-box">

                <v-icon icon="mdi-comment-outline"
                        size="32" />

                <p>No comments yet</p>

                <span>
                  Start the conversation about this task.
                </span>

              </div>

              <!-- Comment editor -->
              <div class="comment-editor">

                <v-textarea v-model="newComment"
                            placeholder="Leave a comment..."
                            variant="outlined"
                            rows="4"
                            auto-grow
                            hide-details />

                <div class="comment-actions">

                  <span v-if="replyingTo">
                    Replying to comment
                  </span>

                  <v-btn v-if="replyingTo"
                         variant="text"
                         size="small"
                         @click="cancelReply">
                    Cancel reply
                  </v-btn>

                  <v-spacer />

                  <v-btn color="primary"
                         :disabled="!newComment.trim()"
                         @click="addComment">
                    {{ replyingTo ? 'Reply' : 'Comment' }}
                  </v-btn>

                </div>

              </div>

            </section>

          </v-col>

          <!-- Sidebar -->
          <v-col cols="12"
                 md="4">

            <aside class="task-sidebar">

              <!-- Status -->
              <div class="sidebar-section">

                <div class="sidebar-label">
                  Status
                </div>

                <v-select v-model="editStatus"
                          :items="statusOptions"
                          item-title="label"
                          item-value="value"
                          variant="outlined"
                          density="comfortable"
                          hide-details />

              </div>

              <!-- Priority -->
              <div class="sidebar-section">

                <div class="sidebar-label">
                  Priority
                </div>

                <v-select v-model="editPriority"
                          :items="priorityOptions"
                          item-title="label"
                          item-value="value"
                          variant="outlined"
                          density="comfortable"
                          hide-details />

              </div>

              <!-- Task Type -->
              <div class="sidebar-section">

                <div class="sidebar-label">
                  Task Type
                </div>

                <v-select v-model="editTaskType"
                          :items="taskTypeOptions"
                          item-title="label"
                          item-value="value"
                          variant="outlined"
                          density="comfortable"
                          hide-details />

              </div>

              <!-- Creator -->
              <div class="sidebar-section">

                <div class="sidebar-label">
                  Created By
                </div>

                <div class="creator">

                  <v-avatar size="32"
                            color="primary">

                    <span>
                      {{ getInitials(creatorName) }}
                    </span>

                  </v-avatar>

                  <span>
                    {{ creatorName }}
                  </span>

                </div>

              </div>

              <!-- Assignees -->
              <div class="sidebar-section">

                <div class="sidebar-label">
                  Assignees
                </div>

                <div v-if="task.assignments?.length"
                     class="sidebar-assignees">

                  <div v-for="assignment in task.assignments"
                       :key="assignment.userId"
                       class="sidebar-assignee">

                    <v-avatar size="28"
                              color="primary">

                      {{ getInitials(assignment.username) }}

                    </v-avatar>

                    <span>
                      {{ assignment.username }}
                    </span>

                  </div>

                </div>

                <span v-else
                      class="empty-text">
                  Unassigned
                </span>

              </div>

            </aside>

          </v-col>

        </v-row>

      </template>

      <!-- Error -->
      <div v-else
           class="error-state">

        <v-icon icon="mdi-alert-circle-outline"
                size="48" />

        <h2>Task not found</h2>

        <v-btn color="primary"
               @click="goBack">
          Back to Backlog
        </v-btn>

      </div>

    </v-container>

  </div>
</template>

<script setup lang="ts">
  import { computed, onMounted, ref } from 'vue'
  import { useRoute, useRouter } from 'vue-router'
  import { useTaskStore } from '@/stores/taskStore'
  import type { Task } from '@/models/Task'
  import type { TaskComment } from '@/models/TaskComment'
  import type { TaskAttachment } from '@/models/TaskAttachment'

  const route = useRoute()
  const router = useRouter()
  const taskStore = useTaskStore()

  const loading = ref(true)

  const task = ref<Task | null>(null)

  const isEditing = ref(false)

  const editTitle = ref('')
  const editDescription = ref('')
  const editStatus = ref('')
  const editPriority = ref('')
  const editTaskType = ref('')

  const newComment = ref('')

  const replyingTo = ref<string | null>(null)

  const fileInput = ref<HTMLInputElement | null>(null)

  const attachments = ref<TaskAttachment[]>([])

  const comments = ref<TaskComment[]>([])

  const statusOptions = [
    { label: 'To Do', value: 'toDo' },
    { label: 'In Progress', value: 'inProgress' },
    { label: 'In Review', value: 'review' },
    { label: 'Done', value: 'done' }
  ]

  const priorityOptions = [
    { label: 'Low', value: 'low' },
    { label: 'Medium', value: 'medium' },
    { label: 'High', value: 'high' }
  ]

  const taskTypeOptions = [
    { label: 'Task', value: 'task' },
    { label: 'Bug', value: 'bug' },
    { label: 'Feature', value: 'feature' }
  ]

  const creatorName = computed(() => {
    return `User #${task.value?.createdById ?? ''}`
  })

  const rootComments = computed(() => {
    return comments.value.filter(
      comment => comment.parentCommentId === null
    )
  })

  function startEditing() {
    if (!task.value) {
      return
    }

    editTitle.value = task.value.title
    editDescription.value = task.value.description

    editStatus.value =
      task.value.taskDetails?.status ?? 'toDo'

    editPriority.value =
      task.value.taskDetails?.priority ?? 'low'

    editTaskType.value =
      task.value.taskDetails?.taskType ?? 'task'

    isEditing.value = true
  }

  function cancelEditing() {
    isEditing.value = false
  }

  async function saveTask() {
    if (!task.value) {
      return
    }

    /*
     * API update endpoint will go here.
     *
     * For now we update the local task so the editor works
     * without requiring the update endpoint.
     */

    task.value.title = editTitle.value
    task.value.description = editDescription.value

    task.value.taskDetails = {
      status: editStatus.value,
      priority: editPriority.value,
      taskType: editTaskType.value
    }

    isEditing.value = false
  }

  function triggerFileInput() {
    fileInput.value?.click()
  }

  function handleFiles(event: Event) {
    const input = event.target as HTMLInputElement

    if (!input.files) {
      return
    }

    /*
     * These are only stored locally for now.
     * The actual upload endpoint can replace this later.
     */

    for (const file of input.files) {

      attachments.value.push({
        attachmentId: crypto.randomUUID(),
        fileName: file.name,
        fileUrl: URL.createObjectURL(file),
        contentType: file.type,
        fileSize: file.size,
        uploadedById: task.value?.createdById ?? 0,
        uploadedAt: new Date().toISOString()
      })
    }

    input.value = ''
  }

  function removeAttachment(id: string) {
    const attachment = attachments.value.find(
      attachment => attachment.attachmentId === id
    )

    if (attachment?.fileUrl.startsWith('blob:')) {
      URL.revokeObjectURL(attachment.fileUrl)
    }

    attachments.value =
      attachments.value.filter(
        attachment => attachment.attachmentId !== id
      )
  }

  function startReply(commentId: string) {
    replyingTo.value = commentId
  }

  function cancelReply() {
    replyingTo.value = null
  }

  function addComment() {
    const content = newComment.value.trim()

    if (!content || !task.value) {
      return
    }

    const comment: TaskComment = {
      commentId: crypto.randomUUID(),
      userId: task.value.createdById,
      username: creatorName.value,
      content,
      parentCommentId: replyingTo.value,
      createdAt: new Date().toISOString()
    }

    comments.value.push(comment)

    newComment.value = ''
    replyingTo.value = null
  }

  function formatDate(date: string) {
    if (!date) {
      return ''
    }

    return new Date(date).toLocaleDateString()
  }

  function formatFileSize(size: number) {
    if (size < 1024) {
      return `${size} B`
    }

    if (size < 1024 * 1024) {
      return `${(size / 1024).toFixed(1)} KB`
    }

    return `${(size / (1024 * 1024)).toFixed(1)} MB`
  }

  function getInitials(username: string) {
    if (!username) {
      return '?'
    }

    return username
      .split(' ')
      .map(part => part.charAt(0))
      .join('')
      .substring(0, 2)
      .toUpperCase()
  }

  function goBack() {
    router.push('/backlog')
  }

  async function loadTask() {
    loading.value = true

    try {
      const taskId = Number(route.params.taskId)

      if (!taskStore.tasks.length) {
        await taskStore.fetchTasks()
      }

      task.value =
        taskStore.tasks.find(
          item => item.taskId === taskId
        ) ?? null

      /*
       * Once the API returns JSONB comments and attachments,
       * initialize them here.
       */

      if (task.value?.comments) {
        comments.value = task.value.comments as TaskComment[]
      }

      if (task.value?.attachments) {
        attachments.value =
          task.value.attachments as TaskAttachment[]
      }

    } finally {
      loading.value = false
    }
  }

  onMounted(loadTask)
</script>

<style scoped>
  .task-page {
    min-height: 100vh;
    background: #101525;
    color: #eef1f8;
  }

  .task-header {
    background: #161c2c;
    border-bottom: 1px solid #2e3856;
  }

  .header-inner {
    max-width: 1400px;
    margin: 0 auto;
    padding: 14px 32px;
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  .task-header-actions {
    display: flex;
    align-items: center;
    gap: 8px;
  }

  .task-container {
    width: 95%;
    max-width: 2000px;
    margin-left: auto;
    margin-right: auto;
    padding-top: 32px;
    padding-bottom: 80px;
  }

  .task-heading {
    margin-bottom: 18px;
  }

  .task-number {
    color: #697493;
    font-size: 14px;
    margin-bottom: 4px;
  }

  .task-title {
    color: #eef1f8;
    font-size: 30px;
    font-weight: 600;
    line-height: 1.3;
    word-break: break-word;
  }

  .task-meta {
    display: flex;
    gap: 8px;
    margin-top: 10px;
    color: #697493;
    font-size: 12px;
  }

  .heading-divider {
    margin-bottom: 28px;
    border-color: #2e3856;
  }

  .task-section {
    margin-bottom: 36px;
  }

  .section-heading {
    display: flex;
    align-items: center;
    gap: 12px;
    margin-bottom: 14px;
  }

    .section-heading h2 {
      margin: 0;
      color: #eef1f8;
      font-size: 18px;
      font-weight: 600;
    }

  .comment-count {
    color: #697493;
    font-size: 13px;
    font-weight: 400;
  }

  .description-content {
    color: #c2c9dc;
    font-size: 14px;
    line-height: 1.7;
  }

    .description-content p {
      margin: 0;
      white-space: pre-wrap;
    }

  .empty-text {
    color: #697493;
  }

  .empty-box {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    min-height: 150px;
    border: 1px dashed #384361;
    border-radius: 8px;
    color: #697493;
    text-align: center;
  }

    .empty-box p {
      margin: 8px 0 2px;
      color: #9aa4c2;
      font-size: 14px;
    }

    .empty-box span {
      font-size: 12px;
    }

  .attachments {
    display: flex;
    flex-direction: column;
    gap: 8px;
  }

  .attachment {
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 12px 14px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
  }

  .attachment-info {
    flex: 1;
    min-width: 0;
  }

  .attachment-name {
    color: #eef1f8;
    font-size: 13px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .attachment-meta {
    margin-top: 3px;
    color: #697493;
    font-size: 11px;
  }

  .comments {
    display: flex;
    flex-direction: column;
    gap: 14px;
  }

  .comment-editor {
    margin-top: 18px;
    padding: 14px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
  }

  .comment-actions {
    display: flex;
    align-items: center;
    margin-top: 10px;
    color: #697493;
    font-size: 12px;
  }

  .task-sidebar {
    position: sticky;
    top: 24px;
    background: #161c2c;
    border: 1px solid #2e3856;
    border-radius: 8px;
    padding: 18px;
  }

  .sidebar-section {
    padding: 16px 0;
    border-bottom: 1px solid #2e3856;
  }

    .sidebar-section:first-child {
      padding-top: 0;
    }

    .sidebar-section:last-child {
      border-bottom: none;
      padding-bottom: 0;
    }

  .sidebar-label {
    margin-bottom: 8px;
    color: #9aa4c2;
    font-size: 12px;
    font-weight: 600;
  }

  .creator {
    display: flex;
    align-items: center;
    gap: 10px;
    color: #eef1f8;
    font-size: 13px;
  }

  .sidebar-assignees {
    display: flex;
    flex-direction: column;
    gap: 8px;
  }

  .sidebar-assignee {
    display: flex;
    align-items: center;
    gap: 9px;
    color: #c2c9dc;
    font-size: 13px;
  }

  .loading-state,
  .error-state {
    min-height: 400px;
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 14px;
    color: #697493;
  }

    .error-state h2 {
      margin: 0;
      color: #eef1f8;
    }

  @media (max-width: 960px) {
    .header-inner {
      padding: 12px 20px;
    }

    .task-container {
      padding: 24px 20px 60px;
    }

    .task-sidebar {
      position: static;
    }
  }

  @media (max-width: 600px) {
    .header-inner {
      padding: 10px 14px;
    }

    .task-header-actions {
      gap: 4px;
    }

    .task-title {
      font-size: 24px;
    }

    .task-meta {
      flex-wrap: wrap;
    }

    .task-container {
      padding: 20px 14px 50px;
    }
  }
</style>
