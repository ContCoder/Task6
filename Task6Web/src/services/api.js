const API_BASE_URL = 'https://localhost:7211/api' 

async function requester(url, options = {}) {
  try {
    const response = await fetch(url, options)
    
    if (!response.ok) {
      throw new Error('Error: ' + response.status)
    }
    
    return await response.json()
  } catch (error) {
    console.error('Error:', error)
    throw error
  }
}

export async function getPresentations() {
  const url = API_BASE_URL + '/presentation'
  return await requester(url)
}

export async function getPresentation(id) {
  const url = API_BASE_URL + '/presentation/' + id
  return await requester(url)
}

export async function createPresentation(_title) {
  const url = API_BASE_URL + '/presentation'
  const options = {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(
      {
        title: _title,
        creatorId: 1,
        createdAt: new Date().toISOString(),
        slides: [],
        connectedUsers: []
      })
  }
  
  return await requester(url, options)
}

export async function updateSlide(slideId, content) {
  const url = API_BASE_URL + '/slides/' + slideId
  const options = {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({
      content: content
    })
  }
  
  return await requester(url, options)
}

export default {
  getPresentations,
  getPresentation,
  createPresentation,
  updateSlide
}
