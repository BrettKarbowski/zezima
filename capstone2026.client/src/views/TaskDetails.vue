<template>

  <ResourceAccessError v-if="accessError" />

  <template v-else>
  <div class="task-page">

    <!-- Header -->
    <header class="task-header">
      <div class="header-inner">

        <v-btn variant="text"
               prepend-icon="mdi-arrow-left"
               @click="goBack">
          Go Back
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
                 :loading="saving"
                 :disabled="saving"
                 @click="saveTask">
            Save
          </v-btn>

          <v-btn v-if="!isEditing"
                 color="error"
                 variant="outlined"
                 prepend-icon="mdi-delete"
                 @click="deleteTask">
            Delete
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
            <section class="task-section attachments-section">

              <div class="section-header">
                <h2>Attachments</h2>
              </div>

              <!-- Existing attachments -->
              <div v-if="visibleAttachments.length > 0"
                   class="attachments-list">

                <div v-for="attachment in visibleAttachments"
                     :key="attachment.attachmentId"
                     class="attachment-item">

                  <div class="attachment-thumbnail">
                    <img v-if="attachmentPreviews[attachment.attachmentId]"
                         :src="attachmentPreviews[attachment.attachmentId]"
                         :alt="attachment.fileName" />

                    <v-icon v-else
                            size="32">
                      {{ getAttachmentIcon(attachment.contentType) }}
                    </v-icon>
                  </div>

                  <div class="attachment-info">

                    <div class="attachment-name">
                      {{ attachment.fileName }}
                    </div>

                    <div class="attachment-meta">
                      {{ formatFileSize(attachment.fileSize) }}

                      <span v-if="attachment.uploadedAt">
                        • {{ formatDate(attachment.uploadedAt) }}
                      </span>
                    </div>

                  </div>

                  <div class="attachment-actions">

                    <v-btn icon="mdi-download"
                           variant="text"
                           size="small"
                           title="Download attachment"
                           @click="downloadAttachment(attachment)" />

                    <v-btn v-if="isEditing"
                           icon="mdi-delete"
                           variant="text"
                           size="small"
                           title="Remove attachment"
                           @click="markAttachmentForRemoval(attachment)" />

                  </div>

                </div>

              </div>

              <!-- No attachments -->
              <div v-else
                   class="no-attachments">
                No attachments available.
              </div>

              <!-- Attachments marked for deletion -->
              <div v-if="isEditing && attachmentsToRemove.length > 0"
                   class="pending-removals">

                <h3>Attachments to remove</h3>

                <div v-for="attachment in attachmentsToRemove"
                     :key="attachment.attachmentId"
                     class="pending-removal-item">

                  <span>
                    {{ attachment.fileName }}
                  </span>

                  <v-btn size="small"
                         variant="text"
                         prepend-icon="mdi-undo"
                         @click="undoAttachmentRemoval(attachment)">
                    Undo
                  </v-btn>

                </div>

              </div>

              <!-- New attachments -->
              <div v-if="isEditing"
                   class="new-attachments">

                <v-file-input v-model="selectedFiles"
                              label="Add attachments"
                              prepend-icon="mdi-paperclip"
                              variant="outlined"
                              multiple
                              show-size
                              hide-details />

                <div v-if="selectedFiles.length > 0"
                     class="selected-files">

                  <div v-for="(file, index) in selectedFiles"
                       :key="`${file.name}-${index}`"
                       class="selected-file">

                    <div class="selected-file-info">

                      <v-icon>
                        {{ getAttachmentIcon(file.type) }}
                      </v-icon>

                      <span>{{ file.name }}</span>

                      <span class="file-size">
                        {{ formatFileSize(file.size) }}
                      </span>

                    </div>

                    <v-btn icon="mdi-close"
                           variant="text"
                           size="small"
                           @click="removeSelectedFile(index)" />

                  </div>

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
                          hide-details
                          :disabled="!isEditing" />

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
                          hide-details
                          :disabled="!isEditing" />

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
                          hide-details
                          :disabled="!isEditing" />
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

              <!-- Labels -->
              <div class="sidebar-section">
                <div class="sidebar-label">
                  Labels
                </div>

                <!-- Edit mode -->
                <v-combobox
                  v-if="isEditing"
                  v-model="editLabels"
                  label="Add labels"
                  placeholder="Type a label and press Enter..."
                  variant="outlined"
                  density="comfortable"
                  multiple
                  chips
                  closable-chips
                  hide-details
                  clearable
                />

                <!-- View mode -->
                <div v-else-if="task.taskDetails?.labels?.length"
                     class="sidebar-labels">
                  <v-chip
                    v-for="label in task.taskDetails.labels"
                    :key="label"
                    size="small"
                    color="primary"
                    variant="tonal">
                    {{ label }}
                  </v-chip>
                </div>

                <span v-else class="empty-text">
                  No labels
                </span>
              </div>

            </aside>

          </v-col>

        </v-row>

        <!-- Comments -->
        <section class="task-section comments-section">

          <!-- Comments Heading -->
          <div class="section-heading">
            <h2>Comments</h2>
          </div>

          <div v-if="orderedComments.length"
               class="comments-list">

            <div v-for="item in orderedComments"
                 :key="item.comment.commentId"
                 class="comment"
                 :style="{
                marginLeft: `${item.depth * 40}px`
              }">

              <div class="comment-header">
                <v-avatar size="32"
                          color="primary">
                  {{ getInitials(item.comment.username) }}
                </v-avatar>

                <div class="comment-author">

                  <strong>
                    {{ item.comment.username }}
                  </strong>

                  <span>
                    {{ formatDate(item.comment.createdAt) }}
                  </span>

                </div>

              </div>

              <div class="comment-body">
                {{ item.comment.content }}
              </div>

              <v-btn variant="text"
                     size="small"
                     prepend-icon="mdi-reply"
                     @click="replyToComment(item.comment)">
                Reply
              </v-btn>
            </div>
          </div>

          <div v-else
               class="empty-text comments-empty">
            No comments yet.
          </div>

          <div class="comment-editor">
            <div v-if="replyingTo"
                 class="replying-to">
              <span> Replying to {{ replyingTo.username }}</span>

              <v-btn variant="text"
                     size="small"
                     @click="cancelReply">
                Cancel
              </v-btn>
            </div>

            <v-textarea v-model="newComment"
                        label="Write a comment..."
                        variant="outlined"
                        rows="3"
                        auto-grow
                        hide-details />

            <div class="comment-actions">
              <v-btn color="primary"
                     prepend-icon="mdi-comment-plus"
                     :disabled="!newComment.trim()"
                     @click="addComment">
                Add Comment
              </v-btn>
            </div>
          </div>
        </section>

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
</template>

<script setup lang="ts">
  import { computed, onMounted, ref } from 'vue'
  import { useRoute, useRouter } from 'vue-router'
  import { useTaskStore } from '@/stores/taskStore'
  import axios from 'axios'
  import 'vuetify/styles'
  import '@mdi/font/css/materialdesignicons.css'
  import { createVuetify } from 'vuetify'
  import type { Task } from '@/models/Task'
  import type { TaskComment } from '@/models/TaskComment'
  import type { TaskAttachment } from '@/models/TaskAttachment'
  import ResourceAccessError from '@/components/ResourceAccessError.vue'

  const route = useRoute()
  const router = useRouter()
  const taskStore = useTaskStore()
  const accessError = ref(false)

  const API_BASE_URL = (
    import.meta.env.VITE_API_URL ?? ''
  ).replace(/\/$/, '')

  function isResourceAccessError(error: unknown): boolean {
    return axios.isAxiosError(error) && [403, 404].includes(error.response?.status ?? 0)
  }

  const loading = ref(true)
  const saving = ref(false)

  const task = ref<Task | null>(null)

  const isEditing = ref(true)

  const editTitle = ref('')
  const editDescription = ref('')
  const editStatus = ref('')
  const editPriority = ref('')
  const editTaskType = ref('')
  const editLabels = ref<string[]>([])

  const newComment = ref('')
  const replyingTo = ref<TaskComment | null>(null)

  const selectedFiles = ref<File[]>([])
  const attachmentsToRemove = ref<TaskAttachment[]>([])
  const attachmentPreviews = ref<Record<string, string>>({})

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
    { label: 'Task', value: 'task', icon: 'mdi-checkbox-marked-outline' },
    { label: 'Bug', value: 'bug', icon: 'mdi-bug' },
    { label: 'Feature', value: 'feature', icon: 'mdi-lightbulb-outline' }
  ]

  // Attachments section

  // Return all attachments that are not marked for removal to be displayed on the page
  const visibleAttachments = computed(() => {
    if (!task.value?.attachments) {
      return []
    }

    console.log('Task attachments:', task.value.attachments)

    const removedIds = new Set(
      attachmentsToRemove.value.map(attachment => attachment.attachmentId)
    )

    return task.value.attachments.filter(attachment => !removedIds.has(attachment.attachmentId))
  })

  const creatorName = computed(() => {
    return `User #${task.value?.createdById ?? ''}`
  })

  /*
   * Flatten the comment tree while preserving the actual
   * parent/child relationship.
   *
   * Example:
   *
   * Root
   *   Reply
   *     Reply to Reply
   *       Reply to Reply
   *   Reply
   *
   * Each item gets a depth that is used by the template
   * to visually indent it.
   */
  const orderedComments = computed(() => {
    const comments = task.value?.comments ?? []

    if (!comments.length) {
      return []
    }

    const commentsById = new Map<string, TaskComment>()

    for (const comment of comments) {
      commentsById.set(comment.commentId, comment)
    }

    const childrenByParent = new Map<string, TaskComment[]>()

    for (const comment of comments) {
      if (!comment.parentCommentId) {
        continue
      }

      const children =
        childrenByParent.get(comment.parentCommentId) ?? []

      children.push(comment)

      childrenByParent.set(
        comment.parentCommentId,
        children
      )
    }

    const result: {
      comment: TaskComment
      depth: number
    }[] = []

    const visited = new Set<string>()

    function addComment(
      comment: TaskComment,
      depth: number
    ) {
      if (visited.has(comment.commentId)) {
        return
      }

      visited.add(comment.commentId)

      result.push({
        comment,
        depth
      })

      const replies =
        childrenByParent.get(comment.commentId) ?? []

      for (const reply of replies) {
        addComment(reply, depth + 1)
      }
    }

    /*
     * Start with comments that have no parent.
     */
    for (const comment of comments) {
      if (comment.parentCommentId === null) {
        addComment(comment, 0)
      }
    }

    /*
     * If a comment references a parent that doesn't exist,
     * still display it instead of silently losing it.
     */
    for (const comment of comments) {
      if (!visited.has(comment.commentId)) {
        addComment(comment, 0)
      }
    }

    return result
  })

  function startEditing() {
    if (!task.value) {
      return
    }

    editTitle.value = task.value.title

    editDescription.value =
      task.value.description

    editStatus.value =
      task.value.taskDetails?.status ?? 'toDo'

    editPriority.value =
      task.value.taskDetails?.priority ?? 'low'

    editTaskType.value =
      task.value.taskDetails?.taskType ?? 'task'

    editLabels.value =
      task.value.taskDetails?.labels ?? []

    selectedFiles.value = []
    attachmentsToRemove.value = []
   
    isEditing.value = true
  }

  function cancelEditing() {
    if (!task.value) {
      return
    }

    editTitle.value = task.value.title

    editDescription.value =
      task.value.description

    editStatus.value =
      task.value.taskDetails?.status ?? 'toDo'

    editPriority.value =
      task.value.taskDetails?.priority ?? 'low'

    editTaskType.value =
      task.value.taskDetails?.taskType ?? 'task'

    editLabels.value = [
      ...(task.value.taskDetails?.labels ?? [])
    ]

    selectedFiles.value = []
    attachmentsToRemove.value = []

    isEditing.value = false
  }

  async function saveTask() {
    if (!task.value || saving.value) {
      return
    }

    try {
      saving.value = true

      const existingTask = task.value
      const existingAttachments = [...(existingTask.attachments ?? [])]
      const existingComments = [...(existingTask.comments ?? [])]

      const updatedTask = await taskStore.updateTask(
        task.value.taskId,
        {
          title: editTitle.value,

          description: editDescription.value,

          taskDetails: {
            status: editStatus.value,
            priority: editPriority.value,
            taskType: editTaskType.value,
            labels: editLabels.value
              .map(label => label.trim())
              .filter((label, index, labels) =>
                label.length > 0 &&
                labels.findIndex(
                  existing => existing.toLowerCase() === label.toLowerCase()
                ) === index
              )
          }
        }
      )

      task.value = {
        ...existingTask,
        ...updatedTask,
        attachments: existingAttachments,
        comments: updatedTask.comments ?? existingComments
      }

      for (const file of selectedFiles.value) {
        const formData = new FormData()

        formData.append('file', file)

        const response = await axios.post<TaskAttachment>(
          `${API_BASE_URL}/api/tasks/${task.value!.taskId}/attachments`,
          formData,
          {
            withCredentials: true
          }
        )

        console.log('Upload response:', response.data)

        task.value!.attachments ??= []
        task.value!.attachments.push(response.data)

        await loadAttachmentPreview(response.data)
      }

      for (const attachment of attachmentsToRemove.value) {
        const response = await axios.delete<TaskAttachment[]>(
          `${API_BASE_URL}/api/tasks/${task.value!.taskId}/attachments/${attachment.attachmentId}`,
          {
            withCredentials: true
          }
        )

        task.value!.attachments = response.data
      }

      selectedFiles.value = []
      attachmentsToRemove.value = []

      isEditing.value = false

    } catch (error) {
      console.error(
        'Failed to save task:',
        error
      )
    } finally {
      saving.value = false
    }
  }

  // Add attachments to the list of attachments to be removed if they haven't already been added
  function markAttachmentForRemoval(attachment: TaskAttachment) {
    if (attachmentsToRemove.value.some(item => item.attachmentId === attachment.attachmentId)) {
      return
    }

    attachmentsToRemove.value.push(attachment)
  }

  // Remove selected attachment from the list of attachments to be removed
  function undoAttachmentRemoval(attachment: TaskAttachment) {
    attachmentsToRemove.value = attachmentsToRemove.value.filter(item => item.attachmentId !== attachment.attachmentId)
  }

  function removeSelectedFile(index: number) {
    selectedFiles.value.splice(index, 1)
  }

  async function downloadAttachment(attachment: TaskAttachment) {
    console.log('Download function received:', attachment)
    console.log('Attachment ID:', attachment?.attachmentId)

    if (task.value) {
      try {
        const response = await axios.get(
          `${API_BASE_URL}/api/tasks/${task.value!.taskId}/attachments/${attachment.attachmentId}`,
          {
            responseType: 'blob',
            withCredentials: true
          }
        )

        const url = URL.createObjectURL(response.data)
        const link = document.createElement('a')

        link.href = url
        link.download = attachment.fileName

        document.body.appendChild(link)

        link.click()
        link.remove()

        setTimeout(() => URL.revokeObjectURL(url), 1000)
      } catch (error) {
        console.error('Failed to download attachment:', error)
      }
    }
  }

  function getAttachmentIcon(contentType: string) {
    if (contentType.startsWith('image/')) {
      return 'mdi-file-image'
    } else if (contentType.startsWith('video/')) {
      return 'mdi-file-video'
    } else if (contentType.startsWith('audio/')) {
      return 'mdi-file-music'
    } else if (contentType === 'application/pdf') {
      return 'mdi-file-pdf'
    } else if (contentType.startsWith('text/')) {
      return 'mdi-file-document-outline'
    } else if (
      contentType === 'application/zip' ||
      contentType === 'application/x-rar-compressed' ||
      contentType === 'application/x-7z-compressed'
    ) {
      return 'mdi-folder-zip'
    } else {
      return 'mdi-file-outline'
    }
  }

  function formatFileSize(size: number) {
    if (size < 1024) {
      return `${size} B`
    } else if (size < 1024 ** 2) {
      return `${(size / 1024).toFixed(1)} KB`
    } else if (size < 1024 ** 3) {
      return `${(size / (1024 ** 2)).toFixed(1)} MB`
    } else {
      return `${(size / (1024 ** 3)).toFixed(1)} GB`
    }
  }

  // Attachment Thumbnail functions
  function isImageAttachment(contentType: string) {
    return contentType.startsWith('image/')
  }

  async function loadAttachmentPreview(attachment: TaskAttachment) {
    if (!isImageAttachment(attachment.contentType)) {
      return
    }

    try {
      const response = await axios.get(
        `${API_BASE_URL}/api/tasks/${task.value!.taskId}/attachments/${attachment.attachmentId}`,
        {
          responseType: 'blob',
          withCredentials: true
        }
      )

      const reader = new FileReader()

      reader.onload = () => {
        attachmentPreviews.value[attachment.attachmentId] = reader.result as string
      }

      reader.readAsDataURL(response.data)
    } catch (error){
      console.error('Failed to load attachment preview:', error)
    }
  }

  async function loadAttachmentPreviews() {
    if (!task.value?.attachments){
      return
    }

    await Promise.all(
      task.value.attachments.map(attachment =>
        loadAttachmentPreview(attachment)
      )
    )
  }

  function formatDate(date: string) {
    if (!date) {
      return ''
    }

    return new Date(date).toLocaleDateString()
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
    router.go(-1)
  }

  async function loadTask() {
    loading.value = true
    accessError.value = false

    try {
      const taskId = Number(route.params.taskId)

      // Validate the task ID
      if (!Number.isInteger(taskId) || taskId <= 0) {
        accessError.value = true
        task.value = null
        return
      }

      task.value = await taskStore.fetchTask(taskId)

      // Task doesn't exist
      if (!task.value) {
        accessError.value = true
        return
      }

      console.log('Attachments immediately after fetch:', task.value?.attachments)

      if (task.value) {
        editTitle.value = task.value.title
        editDescription.value = task.value.description

        editStatus.value = task.value.taskDetails?.status ?? 'toDo'
        editPriority.value = task.value.taskDetails?.priority ?? 'low'
        editTaskType.value = task.value.taskDetails?.taskType ?? 'task'
        editLabels.value = [...(task.value.taskDetails?.labels ?? [])]
      }
    } catch (error) {
      console.error('Failed to load task:', error)

      if (isResourceAccessError(error)) {
        accessError.value = true
      } else {
        task.value = null
      }

    } finally {
      loading.value = false
    }
  }

  async function deleteTask() {
    if (!task.value) {
      return
    }

    const confirmed = window.confirm(
      `Are you sure you want to delete "${task.value.title}"?`
    )

    if (!confirmed) {
      return
    }

    try {
      await taskStore.deleteTask(task.value.taskId)

      router.push('/backlog')
    } catch (error) {
      console.error('Failed to delete task:', error)
    }
  }

  function replyToComment(comment: TaskComment) {
    replyingTo.value = comment
    newComment.value = ''
  }

  function cancelReply() {
    replyingTo.value = null
    newComment.value = ''
  }

  async function addComment() {
    if (!task.value) {
      return
    }

    const text = newComment.value.trim()

    if (!text) {
      return
    }

    try {
      const comment = await taskStore.addComment(
        task.value.taskId,
        text,
        replyingTo.value?.commentId ?? null
      )

      /*
       * Add the server-generated comment to the page.
       */
      if (!task.value.comments) {
        task.value.comments = []
      }

      if (
        !task.value.comments.some(
          existing =>
            existing.commentId === comment.commentId
        )
      ) {
        task.value.comments.push(comment)
      }

      newComment.value = ''
      replyingTo.value = null

    } catch (error) {
      console.error(
        'Failed to add comment:',
        error
      )
    }
  }

  onMounted(async () => {
    await loadTask()

    // Only load attachment previews if the task was successfully loaded
    if (!accessError.value && task.value) {
      await loadAttachmentPreviews()
    }
  })

</script>

<style scoped>
  .attachment-thumbnail {
      width: 64px;
      height: 64px;
      min-width: 64px;
      border-radius: 8px;
      overflow: hidden;
      display: flex;
      align-items: center;
      justify-content: center;
      background-color: #232b45;
  }
  .attachment-thumbnail img {
      width: 100%;
      height: 100%;
      object-fit: cover;
  }

  .task-page {
    min-height: 100vh;
    background: #101525;
    color: #eef1f8;
  }

  .task-section {
    padding: 20px;
    margin-bottom: 24px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    box-sizing: border-box;
  }

  .task-heading {
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    padding: 8px 12px;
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
    margin-bottom: 10px;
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
    margin-bottom: 18px;
    padding-bottom: 12px;
    border-bottom: 1px solid #2e3856;
  }

    .section-heading h2 {
      margin: 0;
      color: #eef1f8;
      font-size: 18px;
      font-weight: 600;
    }

  .description-content {
    color: #c2c9dc;
    font-size: 14px;
    line-height: 1.7;
    min-height: 60px;
  }

    .description-content p {
      margin: 0;
      white-space: pre-wrap;
    }

  .empty-text {
    color: #697493;
  }

  .task-sidebar {
    position: sticky;
    top: 24px;
    width: 100%;
    box-sizing: border-box;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    padding: 18px;
  }

  .sidebar-section {
    width: 100%;
    min-width: 0;
    padding: 16px 0;
    border-bottom: 1px solid #2e3856;
  }

  .sidebar-section :deep(.v-input) {
      width: 100%;
  }
  .sidebar-section :deep(.v-field) {
      width: 100%;
      box-sizing: border-box;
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

  .sidebar-labels {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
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

  .comments-section {
    margin-top: 12px;
  }

  .comments-list {
    display: flex;
    flex-direction: column;
    gap: 16px;
  }

  .comment {
    padding: 16px;
    background: #161c2c;
    border: 1px solid #2e3856;
    border-radius: 8px;
    box-sizing: border-box;
  }

  .comment-reply {
    margin-left: 40px;
    border-left: 3px solid #8b7cf6;
  }

  .comment-header {
    display: flex;
    align-items: center;
    gap: 10px;
  }

  .comment-header :deep(.v-avatar) {
      flex-shrink: 0;
  }

  .comment-author {
    display: flex;
    flex-direction: column;
    gap: 2px;
    min-width: 0;
  }

    .comment-author strong {
      color: #eef1f8;
      font-size: 13px;
    }

    .comment-author span {
      color: #697493;
      font-size: 11px;
    }

  .comment-body {
    margin-top: 12px;
    color: #c2c9dc;
    font-size: 14px;
    line-height: 1.6;
    white-space: pre-wrap;
    overflow-wrap: anywhere;
  }

  .comment-editor {
    margin-top: 24px;
    padding-top: 20px;
    border-top: 1px solid #2e3856;
  }

  .comment-actions {
    display: flex;
    justify-content: flex-end;
    margin-top: 10px;
  }

  .replying-to {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-bottom: 8px;
    padding: 8px 12px;
    background: #1a2136;
    border-radius: 6px;
    color: #9aa4c2;
    font-size: 12px;
  }

  .comments-empty {
    margin-bottom: 16px;
  }

  /* Attachments */
  .attachments-list {
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 12px;
    min-width: 0;
    background: #161c2c;
    border: 1px solid #2e3856;
    border-radius: 8px;
    box-sizing: border-box;
  }

  .attachment-item {
    padding: 12px 14px;
    background: #101525;
    border: 1px solid #2e3856;
    border-radius: 8px;
  }

  .attachment-icon {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 36px;
    height: 36px;
    flex-shrink: 0;
    background: #202941;
    border-radius: 6px;
    color: #8b7cf6;
  }

  .attachment-info {
    display: flex;
    flex-direction: column;
    flex: 1;
    min-width: 0;
    gap: 4px;
  }

  .attachment-name {
    color: #eef1f8;
    font-size: 13px;
    font-weight: 500;
    overflow-wrap: anywhere;
  }

  .attachment-meta {
    color: #697493;
    font-size: 11px;
  }

  .attachment-actions {
    display: flex;
    align-items: center;
    flex-shrink: 0;
    gap: 4px;
  }

  .no-attachments {
    padding: 24px;
    text-align: center;
    color: #697493;
    background: #161c2c;
    border: 1px dashed #2e3856;
    border-radius: 8px;
  }

  .new-attachments {
    margin-top: 20px;
  }

  .selected-files {
    display: flex;
    flex-direction: column;
    gap: 8px;
    margin-top: 12px;
  }

  .selected-file {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 10px 12px;
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 6px;
  }

  .selected-file-info {
    display: flex;
    align-items: center;
    gap: 10px;
    min-width: 0;
    flex: 1;
    color: #c2c9dc;
    font-size: 13px;
  }

    .selected-file-info span:first-of-type {
      overflow-wrap: anywhere;
    }

    .selected-file-info .file-size {
      flex-shrink: 0;
      color: #697493;
      font-size: 11px;
    }

  .pending-removals {
    margin-top: 18px;
    padding: 14px;
    background: #251c2c;
    border: 1px solid #55334b;
    border-radius: 8px;
  }

    .pending-removals h3 {
      margin-bottom: 10px;
      font-size: 13px;
      color: #e6a3b8;
    }

  .pending-removal-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 6px 0;
    color: #c2c9dc;
    font-size: 13px;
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

  /* General Vuetify field styling */
  .task-page :deep(.v-field) {
    width: 100%;
  }

  /* Text field and select input alignment */
  .task-page :deep(.v-field__input) {
    min-height: 44px;
    padding-top: 10px;
    padding-bottom: 10px;
    padding-left: 14px;
    padding-right: 14px;
    align-items: center;
  }

  /* Textarea alignment */
  .task-page :deep(.v-textarea .v-field__input) {
    align-items: flex-start;
    padding: 12px 14px;
    line-height: 1.6;
  }

  /* Actual textarea element */
  .task-page :deep(.v-textarea textarea) {
    padding-left: 14px;
    align-self: flex-start;
    min-height: 120px;
    line-height: 1.6;
  }

  /* Field labels */
  .task-page :deep(.v-field-label) {
    padding-left: 8px;
    line-height: 1.4;
  }

  /* Ensure fields don't overflow their containers */
  .task-page :deep(.v-input) {
    width: 100%;
    min-width: 0;
  }
</style>
