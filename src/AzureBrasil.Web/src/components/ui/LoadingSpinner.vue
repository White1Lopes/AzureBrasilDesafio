<template>
  <div class="flex justify-center items-center py-8">
    <div class="relative">
      <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      <div class="absolute top-0 left-0 animate-spin rounded-full h-12 w-12 border-t-2 border-blue-200"></div>
    </div>
    <span v-if="text" class="ml-3 text-gray-600">{{ text }}</span>
  </div>
</template>

<script>
export default {
  name: 'LoadingSpinner',
  props: {
    text: {
      type: String,
      default: ''
    }
  }
}
</script>
