<template>
  <div class="shiba-mascot" :class="{ 'is-sleeping': isSleeping }" @click="interact">
    <!-- SHIBA character -->
    <div class="shiba-character">
      <div class="shiba-head">
        <!-- Ears -->
        <div class="ear ear-left"></div>
        <div class="ear ear-right"></div>

        <!-- Face -->
        <div class="face">
          <!-- Eyes -->
          <div class="eye eye-left" :class="{ 'sleeping': isSleeping }">
            <div class="pupil"></div>
            <div class="sparkle"></div>
          </div>
          <div class="eye eye-right" :class="{ 'sleeping': isSleeping }">
            <div class="pupil"></div>
            <div class="sparkle"></div>
          </div>

          <!-- Blush -->
          <div class="blush blush-left"></div>
          <div class="blush blush-right"></div>

          <!-- Nose -->
          <div class="nose"></div>

          <!-- Mouth -->
          <div class="mouth" :class="{ 'happy': isHappy }"></div>
        </div>
      </div>

      <!-- Body -->
      <div class="shiba-body">
        <div class="tail"></div>
      </div>

      <!-- Paws -->
      <div class="paws">
        <div class="paw paw-left"></div>
        <div class="paw paw-right"></div>
      </div>
    </div>

    <!-- Speech bubble -->
    <div v-if="message" class="speech-bubble">
      {{ message }}
    </div>

    <!-- Floating hearts -->
    <div v-if="showHearts" class="hearts">
      <span class="heart" v-for="i in 3" :key="i">💖</span>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'

const isSleeping = ref(false)
const isHappy = ref(true)
const message = ref('')
const showHearts = ref(false)

const messages = [
  'Woof! 🐕',
  'Chào bạn! 🎉',
  'Mua chung nào! 🛒',
  'Rất vui! 😊',
  'Yêu bạn! 💕'
]

const interact = () => {
  // Show hearts
  showHearts.value = true
  setTimeout(() => {
    showHearts.value = false
  }, 1500)

  // Change expression
  isHappy.value = true

  // Show random message
  message.value = messages[Math.floor(Math.random() * messages.length)]

  setTimeout(() => {
    message.value = ''
  }, 2000)
}

// Auto greet
onMounted(() => {
  setTimeout(() => {
    message.value = 'Xin chào! 👋'
    setTimeout(() => {
      message.value = ''
    }, 3000)
  }, 1000)
})
</script>

<style scoped>
.shiba-mascot {
  position: relative;
  width: 100px;
  height: 100px;
  cursor: pointer;
  transition: all 0.3s ease;
}

.shiba-mascot:hover {
  transform: scale(1.1);
}

.shiba-mascot:active {
  transform: scale(0.95);
}

/* SHIBA Character */
.shiba-character {
  position: relative;
  width: 100%;
  height: 100%;
  animation: float 3s ease-in-out infinite;
}

@keyframes float {
  0%, 100% {
    transform: translateY(0) rotate(-3deg);
  }
  50% {
    transform: translateY(-10px) rotate(3deg);
  }
}

/* Head */
.shiba-head {
  position: relative;
  width: 60px;
  height: 60px;
  background: linear-gradient(135deg, var(--shiba-primary) 0%, var(--shiba-light-2) 100%);
  border-radius: 50% 50% 45% 45%;
  margin: 0 auto;
  box-shadow: 0 4px 15px var(--shiba-shadow);
}

/* Ears */
.ear {
  position: absolute;
  width: 20px;
  height: 28px;
  background: linear-gradient(135deg, var(--shiba-primary) 0%, var(--shiba-light-1) 100%);
  border-radius: 50% 50% 0 0;
}

.ear-left {
  top: -8px;
  left: 5px;
  transform: rotate(-30deg);
  animation: earTwitch 2s ease-in-out infinite;
}

.ear-right {
  top: -8px;
  right: 5px;
  transform: rotate(30deg);
  animation: earTwitch 2s ease-in-out infinite 0.5s;
}

@keyframes earTwitch {
  0%, 90%, 100% {
    transform: rotate(-30deg);
  }
  95% {
    transform: rotate(-35deg);
  }
}

/* Face */
.face {
  position: relative;
  width: 100%;
  height: 100%;
}

/* Eyes */
.eye {
  position: absolute;
  width: 10px;
  height: 10px;
  background: var(--shiba-text);
  border-radius: 50%;
  top: 20px;
  animation: blink 4s infinite;
}

.eye.sleeping {
  height: 2px;
  border-radius: 0;
  animation: none;
}

.eye-left {
  left: 12px;
}

.eye-right {
  right: 12px;
}

@keyframes blink {
  0%, 92%, 100% {
    transform: scaleY(1);
  }
  96% {
    transform: scaleY(0.1);
  }
}

.pupil {
  position: absolute;
  width: 5px;
  height: 5px;
  background: white;
  border-radius: 50%;
  top: 2px;
  left: 2px;
}

.sparkle {
  position: absolute;
  width: 3px;
  height: 3px;
  background: white;
  border-radius: 50%;
  top: 1px;
  right: 2px;
  animation: sparkleAnim 1.5s ease-in-out infinite;
}

@keyframes sparkleAnim {
  0%, 100% {
    opacity: 0.3;
    transform: scale(1);
  }
  50% {
    opacity: 1;
    transform: scale(1.5);
  }
}

/* Blush */
.blush {
  position: absolute;
  width: 8px;
  height: 6px;
  background: var(--shiba-accent);
  border-radius: 50%;
  top: 28px;
  opacity: 0.6;
}

.blush-left {
  left: 8px;
}

.blush-right {
  right: 8px;
}

/* Nose */
.nose {
  position: absolute;
  width: 6px;
  height: 5px;
  background: var(--shiba-text);
  border-radius: 50%;
  top: 32px;
  left: 50%;
  transform: translateX(-50%);
}

/* Mouth */
.mouth {
  position: absolute;
  width: 16px;
  height: 8px;
  border: 2px solid var(--shiba-text);
  border-top: none;
  border-radius: 0 0 16px 16px;
  top: 35px;
  left: 50%;
  transform: translateX(-50%);
}

.mouth.happy {
  animation: smile 0.5s ease-in-out;
}

@keyframes smile {
  0%, 100% {
    width: 16px;
  }
  50% {
    width: 20px;
  }
}

/* Body */
.shiba-body {
  position: relative;
  width: 50px;
  height: 40px;
  background: linear-gradient(135deg, var(--shiba-light-1) 0%, var(--shiba-light-3) 100%);
  border-radius: 40% 40% 30% 30%;
  margin: -8px auto 0;
  box-shadow: 0 4px 15px var(--shiba-shadow);
}

/* Tail */
.tail {
  position: absolute;
  width: 25px;
  height: 25px;
  background: linear-gradient(135deg, var(--shiba-primary) 0%, var(--shiba-light-2) 100%);
  border-radius: 50%;
  top: -5px;
  right: -18px;
  transform-origin: left center;
  animation: tailWag 0.6s ease-in-out infinite;
}

@keyframes tailWag {
  0%, 100% {
    transform: rotate(15deg);
  }
  50% {
    transform: rotate(-15deg);
  }
}

/* Paws */
.paws {
  position: relative;
  display: flex;
  justify-content: center;
  gap: 10px;
  margin-top: -5px;
}

.paw {
  width: 12px;
  height: 15px;
  background: linear-gradient(135deg, var(--shiba-light-2) 0%, var(--shiba-light-4) 100%);
  border-radius: 40% 40% 50% 50%;
}

/* Speech Bubble */
.speech-bubble {
  position: absolute;
  top: -40px;
  left: 50%;
  transform: translateX(-50%);
  background: white;
  padding: 8px 12px;
  border-radius: 15px;
  border: 3px solid var(--shiba-primary);
  font-size: 12px;
  font-weight: bold;
  color: var(--shiba-text);
  white-space: nowrap;
  box-shadow: 0 4px 10px var(--shiba-shadow);
  animation: bubblePop 0.3s ease-out;
  z-index: 10;
}

.speech-bubble::after {
  content: '';
  position: absolute;
  bottom: -10px;
  left: 50%;
  transform: translateX(-50%);
  width: 0;
  height: 0;
  border-left: 8px solid transparent;
  border-right: 8px solid transparent;
  border-top: 10px solid var(--shiba-primary);
}

@keyframes bubblePop {
  0% {
    transform: translateX(-50%) scale(0);
    opacity: 0;
  }
  50% {
    transform: translateX(-50%) scale(1.1);
  }
  100% {
    transform: translateX(-50%) scale(1);
    opacity: 1;
  }
}

/* Hearts */
.hearts {
  position: absolute;
  top: -20px;
  left: 50%;
  transform: translateX(-50%);
  display: flex;
  gap: 10px;
}

.heart {
  font-size: 20px;
  animation: heartFloat 1.5s ease-out forwards;
}

.heart:nth-child(1) {
  animation-delay: 0s;
}

.heart:nth-child(2) {
  animation-delay: 0.2s;
}

.heart:nth-child(3) {
  animation-delay: 0.4s;
}

@keyframes heartFloat {
  0% {
    transform: translateY(0) scale(0);
    opacity: 1;
  }
  100% {
    transform: translateY(-60px) scale(1.5);
    opacity: 0;
  }
}
</style>
