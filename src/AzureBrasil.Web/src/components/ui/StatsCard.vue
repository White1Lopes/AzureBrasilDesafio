<template>
  <div 
    class="group relative overflow-hidden rounded-xl p-6 transition-all duration-300 ease-in-out hover:shadow-xl hover:-translate-y-1"
    :class="cardClasses"
  >
    <!-- Background gradient overlay -->
    <div class="absolute inset-0 bg-gradient-to-br opacity-5" :class="gradientOverlay"></div>
    
    <div class="relative flex items-center space-x-4">
      <!-- Icon Container -->
      <div class="flex-shrink-0">
        <div 
          class="flex h-12 w-12 items-center justify-center rounded-lg transition-all duration-300 group-hover:scale-110"
          :class="iconContainerClasses"
        >
          <!-- Users Icon -->
          <UsersIcon v-if="icon === 'users'" class="h-6 w-6" />
          <!-- Login Icon -->
          <ArrowRightOnRectangleIcon v-else-if="icon === 'login'" class="h-6 w-6" />
          <!-- Groups Icon -->
          <UserGroupIcon v-else-if="icon === 'groups'" class="h-6 w-6" />
          <!-- Chart Icon (default) -->
          <ChartBarIcon v-else class="h-6 w-6" />
        </div>
      </div>
      
      <!-- Content -->
      <div class="flex-1 min-w-0">
        <p class="text-sm font-medium truncate" :class="titleClasses">
          {{ title }}
        </p>
        <p class="text-2xl font-bold transition-colors duration-300 group-hover:scale-105 transform origin-left" :class="valueClasses">
          {{ value }}
        </p>
        <p v-if="subtitle" class="text-xs mt-1 truncate" :class="subtitleClasses">
          {{ subtitle }}
        </p>
      </div>
    </div>
    
    <!-- Accent border -->
    <div class="absolute bottom-0 left-0 h-1 w-full transition-all duration-300 group-hover:h-2" :class="accentBorder"></div>
  </div>
</template>

<script>
import { 
  UsersIcon, 
  ArrowRightOnRectangleIcon, 
  UserGroupIcon, 
  ChartBarIcon 
} from '@heroicons/vue/24/outline'
export default {
  name: 'StatsCard',
  components: {
    UsersIcon,
    ArrowRightOnRectangleIcon,
    UserGroupIcon,
    ChartBarIcon
  },
  props: {
    title: {
      type: String,
      required: true
    },
    value: {
      type: [String, Number],
      required: true
    },
    subtitle: {
      type: String,
      default: ''
    },
    icon: {
      type: String,
      default: 'chart',
      validator: (value) => ['users', 'login', 'groups', 'chart'].includes(value)
    },
    variant: {
      type: String,
      default: 'blue',
      validator: (value) => ['blue', 'green', 'purple', 'orange', 'red'].includes(value)
    }
  },
  computed: {
    cardClasses() {
      const variants = {
        blue: 'bg-white border border-blue-100 hover:border-blue-200',
        green: 'bg-white border border-green-100 hover:border-green-200', 
        purple: 'bg-white border border-purple-100 hover:border-purple-200',
        orange: 'bg-white border border-orange-100 hover:border-orange-200',
        red: 'bg-white border border-red-100 hover:border-red-200'
      }
      return variants[this.variant]
    },
    iconContainerClasses() {
      const variants = {
        blue: 'bg-blue-50 text-blue-600 group-hover:bg-blue-100',
        green: 'bg-green-50 text-green-600 group-hover:bg-green-100',
        purple: 'bg-purple-50 text-purple-600 group-hover:bg-purple-100', 
        orange: 'bg-orange-50 text-orange-600 group-hover:bg-orange-100',
        red: 'bg-red-50 text-red-600 group-hover:bg-red-100'
      }
      return variants[this.variant]
    },
    titleClasses() {
      const variants = {
        blue: 'text-gray-600 group-hover:text-blue-600',
        green: 'text-gray-600 group-hover:text-green-600',
        purple: 'text-gray-600 group-hover:text-purple-600',
        orange: 'text-gray-600 group-hover:text-orange-600', 
        red: 'text-gray-600 group-hover:text-red-600'
      }
      return variants[this.variant]
    },
    valueClasses() {
      const variants = {
        blue: 'text-gray-900 group-hover:text-blue-700',
        green: 'text-gray-900 group-hover:text-green-700',
        purple: 'text-gray-900 group-hover:text-purple-700',
        orange: 'text-gray-900 group-hover:text-orange-700',
        red: 'text-gray-900 group-hover:text-red-700'
      }
      return variants[this.variant]
    },
    subtitleClasses() {
      const variants = {
        blue: 'text-gray-500 group-hover:text-blue-500',
        green: 'text-gray-500 group-hover:text-green-500',
        purple: 'text-gray-500 group-hover:text-purple-500',
        orange: 'text-gray-500 group-hover:text-orange-500',
        red: 'text-gray-500 group-hover:text-red-500'
      }
      return variants[this.variant]
    },
    gradientOverlay() {
      const variants = {
        blue: 'from-blue-600 to-blue-800',
        green: 'from-green-600 to-green-800',
        purple: 'from-purple-600 to-purple-800',
        orange: 'from-orange-600 to-orange-800',
        red: 'from-red-600 to-red-800'
      }
      return variants[this.variant]
    },
    accentBorder() {
      const variants = {
        blue: 'bg-gradient-to-r from-blue-500 to-blue-600',
        green: 'bg-gradient-to-r from-green-500 to-green-600',
        purple: 'bg-gradient-to-r from-purple-500 to-purple-600',
        orange: 'bg-gradient-to-r from-orange-500 to-orange-600',
        red: 'bg-gradient-to-r from-red-500 to-red-600'
      }
      return variants[this.variant]
    }
  }
}
</script>
