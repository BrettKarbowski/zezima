<template>
  <header class="app-header">
    <div>
      <h1>TaskFlow <span>Kanban</span></h1>
    </div>
    <button id="addTaskBtn" class="add-task-btn">Add Task</button>
  </header>

  <!-- Kanban board panels -->
  <main class="board" id="board">
    <section class="column" data-status="todo">
      <div class="column-header">
        <h2><span class="dot dot-todo"></span>To Do</h2>
        <span class="task-count" id="count-todo">0</span>
      </div>
      <div class="task-list" id="todo" data-status="todo"></div>
    </section>

    <section class="column" data-status="inprogress">
      <div class="column-header">
        <h2><span class="dot dot-inprogress"></span>In Progress</h2>
        <span class="task-count" id="count-inprogress">0</span>
      </div>
      <div class="task-list" id="inprogress" data-status="inprogress"></div>
    </section>

    <section class="column" data-status="review">
      <div class="column-header">
        <h2><span class="dot dot-review"></span>In Review</h2>
        <span class="task-count" id="count-review">0</span>
      </div>
      <div class="task-list" id="review" data-status="review"></div>
    </section>

    <section class="column" data-status="done">
      <div class="column-header">
        <h2><span class="dot dot-done"></span>Done</h2>
        <span class="task-count" id="count-done">0</span>
      </div>
      <div class="task-list" id="done" data-status="done"></div>
    </section>
  </main>

  <!-- Model for adding new tasks -->
  <div class="modal-overlay" id="modalOverlay">
    <div class="modal">
      <h3 id="modalTitle">Add New Task</h3>
      <label for="taskTitle">Title</label>
      <input type="text" id="taskTitle" placeholder="Enter task title" maxlength="60" />

      <label for="text" id="taskDescription">Description</label>
      <textarea id="taskDescription" placeholder="Add more details..." rows="3"></textarea>

      <label for="taskPriority">Priority</label>
      <select id="taskPriority">
        <option value="low">Low</option>
        <option value="medium">Medium</option>
        <option value="high">High</option>
      </select>

      <div class="modal-actions">
        <button id="cancelTaskBtn" class="cancel-btn">Cancel</button>
        <button id="saveTaskBtn" class="save-btn">Save</button>
      </div>
    </div>
  </div>

  <!-- Delete confirmation toast -->
  <div class="toast" id="toast"></div>
</template>

<script>

</script>

<style>

</style>
