<template>
  <div class="comment-wrapper">

    <div class="comment">

      <div class="comment-header">

        <v-avatar size="30"
                  color="primary">

          {{ getInitials(comment.username) }}

        </v-avatar>

        <div class="comment-user">
          <strong>
            {{ comment.username }}
          </strong>

          <span>
            {{ formatDate(comment.createdAt) }}
          </span>
        </div>

      </div>

      <div class="comment-body">
        {{ comment.content }}
      </div>

      <div class="comment-footer">

        <v-btn variant="text"
               size="small"
               prepend-icon="mdi-reply"
               @click="$emit('reply', comment.commentId)">
          Reply
        </v-btn>

      </div>

    </div>

    <!-- Replies -->
    <div v-for="reply in replies"
         :key="reply.commentId"
         class="reply">

      <CommentItem :comment="reply"
                   :comments="comments"
                   @reply="$emit('reply', $event)" />

    </div>

  </div>
</template>

<script setup lang="ts">
  import { computed } from 'vue'
  import type { TaskComment } from '@/models/TaskComment'

  const props = defineProps<{
    comment: TaskComment
    comments: TaskComment[]
  }>()

  defineEmits<{
    reply: [commentId: string]
  }>()

  const replies = computed(() => {
    return props.comments.filter(comment => comment.parentCommentId === props.comment.commentId)
  })

  function formatDate(date: string) {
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
</script>

<style scoped>
  .comment-wrapper {
    width: 100%;
  }

  .comment {
    background: #1a2136;
    border: 1px solid #2e3856;
    border-radius: 8px;
    overflow: hidden;
  }

  .comment-header {
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 10px 14px;
    background: #202842;
    border-bottom: 1px solid #2e3856;
  }

  .comment-user {
    display: flex;
    flex-direction: column;
    gap: 2px;
    font-size: 12px;
  }

    .comment-user strong {
      color: #eef1f8;
    }

    .comment-user span {
      color: #697493;
      font-size: 11px;
    }

  .comment-body {
    padding: 14px;
    color: #c2c9dc;
    font-size: 13px;
    line-height: 1.6;
    white-space: pre-wrap;
  }

  .comment-footer {
    padding: 0 8px 6px;
  }

  .reply {
    margin-left: 36px;
    margin-top: 10px;
  }
</style>
