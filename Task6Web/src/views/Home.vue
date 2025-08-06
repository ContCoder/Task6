<template>
  <div class="container mt-4">
    <div class="row">
      <div class="col-md-8 mx-auto">
        <h1 class="text-center mb-4">Collaborative Presentations</h1>
        
        <!-- Create New Presentation -->
        <div class="card mb-4">
          <div class="card-body">
            <h5 class="card-title">Create New Presentation</h5>
            <div class="row">
              <div class="col-md-8">
                <input 
                  v-model="newPresentationTitle" 
                  type="text" 
                  class="form-control" 
                  placeholder="Enter presentation title"
                  @keyup.enter="createPresentation"
                >
              </div>
              <div class="col-md-4">
                <button 
                  @click="createPresentation" 
                  class="btn btn-primary w-100"
                  :disabled="!newPresentationTitle.trim()"
                >
                  Create
                </button>
              </div>
            </div>
          </div>
        </div>
        
        <!-- Loading -->
        <div v-if="loading" class="text-center">
          <div class="spinner-border" role="status">
            <span class="visually-hidden">Loading...</span>
          </div>
        </div>
        
        <!-- Presentations List -->
        <div v-else-if="presentations.length > 0">
          <h3>Available Presentations</h3>
          <div class="list-group">
            <div 
              v-for="presentation in presentations" 
              :key="presentation.id"
              class="list-group-item d-flex justify-content-between align-items-center"
            >
              <div>
                <h6 class="mb-1">{{ presentation.title }}</h6>
                <small class="text-muted">
                  Created: {{ formatDate(presentation.createdAt) }} | 
                  Slides: {{ presentation.slides.length }} |
                  Online: {{ presentation.connectedUsers.length }}
                </small>
              </div>
              <button 
                @click="joinPresentation(presentation.id)" 
                class="btn btn-success btn-sm"
              >
                Join
              </button>
            </div>
          </div>
        </div>
        
        <!-- No presentations -->
        <div v-else class="text-center text-muted">
          <p>No presentations available. Create one to get started!</p>
        </div>
      </div>
    </div>
    
    <!-- Join Modal -->
    <div class="modal fade" id="joinModal" tabindex="-1" ref="joinModal">
      <div class="modal-dialog">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">Join Presentation</h5>
            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
          </div>
          <div class="modal-body">
            <label class="form-label">Enter your nickname:</label>
            <input 
              v-model="nickname" 
              type="text" 
              class="form-control" 
              placeholder="Your nickname"
              @keyup.enter="confirmJoin"
            >
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
            <button 
              @click="confirmJoin" 
              class="btn btn-primary"
              :disabled="!nickname.trim()"
            >
              Join
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Modal } from 'bootstrap'
import api from '../services/api'

export default {
  setup() {
    const router = useRouter()
    const presentations = ref([])
    const loading = ref(true)
    const newPresentationTitle = ref('')
    const nickname = ref('')
    const selectedPresentationId = ref(null)
    const joinModal = ref(null)
    let modalInstance = null
    
    const loadPresentations = async () => {
      try {
        loading.value = true
        presentations.value = await api.getPresentations()
      } catch (error) {
        console.error('Error loading presentations:', error)
        alert('Error loading presentations')
      } finally {
        loading.value = false
      }
    }
    
    const createPresentation = async () => {
      if (!newPresentationTitle.value.trim()) return
      
      try {
        const presentation = await api.createPresentation(
          newPresentationTitle.value.trim()
        )
        
        newPresentationTitle.value = ''
        await loadPresentations()
        
        // Auto-join the created presentation
        selectedPresentationId.value = presentation.id
        modalInstance.show()
      } catch (error) {
        console.error('Error creating presentation:', error)
        alert('Error creating presentation')
      }
    }
    
    const joinPresentation = (presentationId) => {
      selectedPresentationId.value = presentationId
      modalInstance.show()
    }
    
    const confirmJoin = () => {
      if (!nickname.value.trim()) return
      
      // Store nickname in localStorage for editor
      localStorage.setItem('userNickname', nickname.value.trim())
      
      modalInstance.hide()
      router.push(`/editor/${selectedPresentationId.value}`)
    }
    
    const formatDate = (dateString) => {
      return new Date(dateString).toLocaleDateString()
    }
    
    onMounted(async () => {
      // Initialize modal
      modalInstance = new Modal(joinModal.value)
      
      // Load presentations
      await loadPresentations()
    })
    
    return {
      presentations,
      loading,
      newPresentationTitle,
      nickname,
      joinModal,
      loadPresentations,
      createPresentation,
      joinPresentation,
      confirmJoin,
      formatDate
    }
  }
}
</script>