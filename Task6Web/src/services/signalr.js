import { HubConnectionBuilder } from '@microsoft/signalr'

let connection = null
let eventHandlers = {}

export async function connectToSignalR() {
  if (connection) {
    return 
  }
  
  connection = new HubConnectionBuilder()
    .withUrl('http://localhost:7211/presentationHub')
    .build()
  
  connection.on('PresentationData', (data) => {
    triggerEvent('presentationData', data)
  })
  
  connection.on('SlideUpdated', (slideId, content) => {
    triggerEvent('slideUpdated', { slideId, content })
  })
  
  connection.on('UsersUpdated', (users) => {
    triggerEvent('usersUpdated', users)
  })
  
  connection.on('Error', (message) => {
    console.error('Error SignalR:', message)
    triggerEvent('error', message)
  })
  
  try {
    await connection.start()
    console.log('SignalR conectado')
  } catch (error) {
    console.error('Error conectando:', error)
    throw error
  }
}

export async function disconnectFromSignalR() {
  if (connection) {
    await connection.stop()
    connection = null
    eventHandlers = {}
    console.log('SignalR disconected')
  }
}

export async function joinPresentation(presentationId, nickname) {
  if (!connection) {
    throw new Error('No connection')
  }
  
  await connection.invoke('JoinPresentation', parseInt(presentationId), nickname)
}

export async function updateSlide(presentationId, slideId, content) {
  if (!connection) {
    throw new Error('No connection')
  }
  
  await connection.invoke('UpdateSlide', parseInt(presentationId), parseInt(slideId), content)
}

export function onSignalREvent(eventName, callback) {
  if (!eventHandlers[eventName]) {
    eventHandlers[eventName] = []
  }
  eventHandlers[eventName].push(callback)
}

function triggerEvent(eventName, data) {
  if (eventHandlers[eventName]) {
    eventHandlers[eventName].forEach(callback => callback(data))
  }
}