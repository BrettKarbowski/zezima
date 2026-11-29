<template>
  <v-dialog :model-value="modelValue"
            max-width="560"
            persistent
            @update:model-value="$emit('update:modelValue', $event)">
    <v-card class="sprint-dialog">
      <div class="dialog-header">
        <div>
          <h2>Start a Sprint</h2>
          <p>Configure the sprint before getting started.</p>
        </div>

        <v-btn icon="mdi-close"
               variant="text"
               aria-label="Close sprint dialog"
               @click="closeDialog" />
      </div>

      <form @submit.prevent="submitSprint">
        <v-card-text class="dialog-content">
          <div class="form-field">
            <label for="sprint-name">Sprint name</label>
            <v-text-field id="sprint-name"
                          v-model="sprintName"
                          placeholder="e.g. Sprint 1"
                          variant="outlined"
                          density="comfortable"
                          hide-details="auto"
                          required />
          </div>

          <div class="date-fields">
            <div class="form-field">
              <label for="sprint-start">Start date</label>
              <v-text-field
                id="sprint-start"
                v-model="startDate"
                type="date"
                variant="outlined"
                density="comfortable"
                hide-details="auto"
              />
            </div>

            <div class="form-field">
              <label for="sprint-end">End date</label>

              <template v-if="!useSpecificEndDate">
                <v-select
                  v-model="sprintWeeks"
                  :items="weekOptions"
                  item-title="title"
                  item-value="value"
                  variant="outlined"
                  density="comfortable"
                  hide-details="auto"
                />

                <button
                  type="button"
                  class="date-toggle"
                  @click="useSpecificEndDate = true"
                >
                  Select a specific date instead
                </button>
              </template>

              <template v-else>
                <v-text-field
                  id="sprint-end"
                  v-model="endDate"
                  type="date"
                  :min="startDate || undefined"
                  variant="outlined"
                  density="comfortable"
                  hide-details="auto"
                />

                <button
                  type="button"
                  class="date-toggle"
                  @click="switchToWeekPicker"
                >
                  Use week picker instead
                </button>
              </template>
            </div>
          </div>

          <p v-if="dateError" class="validation-error">
            {{ dateError }}
          </p>

          <div class="form-field">
            <label for="sprint-goal">Sprint goal</label>
            <v-textarea id="sprint-goal"
                        v-model="sprintGoal"
                        placeholder="What should the team accomplish during this sprint?"
                        variant="outlined"
                        rows="4"
                        auto-grow
                        hide-details="auto" />
          </div>
        </v-card-text>

        <v-card-actions class="dialog-actions">
          <v-btn variant="outlined"
                 class="cancel-btn"
                 @click="closeDialog">
            Cancel
          </v-btn>

          <v-btn type="submit"
                 color="primary"
                 class="start-btn">
            Start Sprint
          </v-btn>
        </v-card-actions>
      </form>
    </v-card>
  </v-dialog>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { type SprintConfiguration } from '@/models/SprintConfiguration.ts'

const props = defineProps<{
  modelValue: boolean
  errorMessage?: string
}>()

const emit = defineEmits<{
  'update:modelValue': [value: boolean]
  start: [configuration: SprintConfiguration]
}>()

const sprintName = ref('')
const startDate = ref('')
const endDate = ref('')
const sprintGoal = ref('')

const sprintWeeks = ref(1)
const useSpecificEndDate = ref(false)

const weekOptions = [
  { title: '1 week', value: 1 },
  { title: '2 weeks', value: 2 },
  { title: '3 weeks', value: 3 }
]

const dateError = computed(() => {
  if (!startDate.value) {
    return 'Please select a start date.'
  }

  if (!endDate.value) {
    return 'Please select an end date.'
  }

  if (endDate.value < startDate.value) {
    return 'The end date must be on or after the start date.'
  }

  return ''
})

function formatDate(date: Date): string {
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')

  return `${year}-${month}-${day}`
}

function calculateEndDate() {
  if (!startDate.value) {
    endDate.value = ''
    return
  }

  const parts = startDate.value.split('-')

  const year = Number(parts[0])
  const month = Number(parts[1])
  const day = Number(parts[2])

  const date = new Date(year, month - 1, day)

  date.setDate(date.getDate() + sprintWeeks.value * 7)

  endDate.value = formatDate(date)
}

function resetForm() {
  sprintName.value = ''
  startDate.value = formatDate(new Date())
  sprintWeeks.value = 1
  useSpecificEndDate.value = false
  sprintGoal.value = ''

  calculateEndDate()
}

function switchToWeekPicker() {
  useSpecificEndDate.value = false
  calculateEndDate()
}

watch(
  () => props.modelValue,
  (isOpen) => {
    if (isOpen) resetForm()
  }
)

watch([startDate, sprintWeeks], () => {
  if (!useSpecificEndDate.value) {
    calculateEndDate()
  }
})

function closeDialog() {
  emit('update:modelValue', false)
}

function submitSprint() {
  if (!sprintName.value.trim() || dateError.value) {
    return
  }

  emit('start', {
    name: sprintName.value.trim(),
    startDate: startDate.value,
    endDate: endDate.value,
    goal: sprintGoal.value.trim()
  })

  closeDialog()
}
</script>


<style scoped>

  .sprint-dialog {
    background: #161c2c;
    color: #eef1f8;
    border: 1px solid #2e3856;
    border-radius: 14px;
  }

  .dialog-header {
    display: flex;
    align-items: flex-start;
    justify-content: space-between;
    gap: 16px;
    padding: 24px 24px 12px;
  }

    .dialog-header h2 {
      margin: 0;
      font-size: 22px;
      font-weight: 600;
    }

    .dialog-header p {
      margin: 8px 0 0;
      color: #9aa4c2;
      font-size: 14px;
    }

  .dialog-content {
    display: flex;
    flex-direction: column;
    gap: 18px;
    padding: 16px 24px 24px;
  }

  .form-field {
    display: flex;
    flex-direction: column;
    gap: 8px;
    width: 100%;
    min-width: 0;
  }

    .form-field label {
      color: #dce2f4;
      font-size: 13px;
      font-weight: 600;
    }

    .form-field :deep(.v-field) {
      box-sizing: border-box;
      width: 100%;
    }

    .form-field :deep(.v-field__input) {
      min-width: 0;
      padding: 12px;
      line-height: 1.5;
    }

  .date-fields {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 16px;
  }

  .date-toggle {
    appearance: none;
    background: transparent;
    border: none;
    box-shadow: none;
    align-self: flex-start;
    padding: 0;
    margin-top: 4px;
    color: #a99fff;
    font-size: 12px;
    text-decoration: underline;
    cursor: pointer;
  }

    .date-toggle:hover {
      background: transparent;
      color: #c5bdff;
    }

    .date-toggle:focus-visible {
      outline: 2px solid #a99fff;
      outline-offset: 3px;
      border-radius: 2px;
    }

  .validation-error {
    margin: -10px 0 0;
    color: #ff8a8a;
    font-size: 12px;
  }

  .dialog-actions {
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    padding: 16px 24px 24px;
  }

  .cancel-btn {
    color: #c3cbe0;
    border-color: #3a4565;
  }

  .start-btn {
    min-height: 40px;
    padding: 0 16px;
    line-height: 1.5;
    white-space: nowrap;
    background: linear-gradient(135deg, #8b7cf6, #6f5cf0);
    color: white;
  }

  @media (max-width: 480px) {
    .dialog-header {
      padding: 20px 18px 12px;
    }

    .dialog-content {
      padding: 14px 18px 20px;
    }

    .date-fields {
      grid-template-columns: 1fr;
    }

    .dialog-actions {
      padding: 12px 18px 20px;
    }
  }
</style>
