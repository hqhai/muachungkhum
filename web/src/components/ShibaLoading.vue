<template>
  <div class="shiba-loading">
    <div class="shiba-container">
      <!-- SHIBA INU SVG with animations -->
      <div class="shiba-dog">
        <div class="shiba-head">
          <!-- Ears -->
          <div class="ear ear-left"></div>
          <div class="ear ear-right"></div>

          <!-- Face -->
          <div class="face">
            <!-- Eyes -->
            <div class="eye eye-left">
              <div class="pupil"></div>
            </div>
            <div class="eye eye-right">
              <div class="pupil"></div>
            </div>

            <!-- Nose -->
            <div class="nose"></div>

            <!-- Mouth -->
            <div class="mouth"></div>
          </div>
        </div>

        <!-- Body -->
        <div class="shiba-body">
          <div class="tail"></div>
        </div>
      </div>

      <!-- Loading text -->
      <div class="loading-text">
        <span v-for="(char, index) in loadingText" :key="index" :style="{ animationDelay: `${index * 0.1}s` }">
          {{ char }}
        </span>
      </div>

      <!-- Paw prints -->
      <div class="paw-prints">
        <span class="paw">🐾</span>
        <span class="paw">🐾</span>
        <span class="paw">🐾</span>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'

const loadingText = ref('Đang tải...')
</script>

<style scoped>
.shiba-loading {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 300px;
  padding: 40px;
}

.shiba-container {
  text-align: center;
}

/* SHIBA INU Dog */
.shiba-dog {
  position: relative;
  width: 120px;
  height: 120px;
  margin: 0 auto 30px;
  animation: shibaBounce 1s ease-in-out infinite;
}

@keyframes shibaBounce {
  0%, 100% {
    transform: translateY(0) rotate(-5deg);
  }
  50% {
    transform: translateY(-20px) rotate(5deg);
  }
}

/* Head */
.shiba-head {
  position: relative;
  width: 80px;
  height: 80px;
  background: linear-gradient(135deg, var(--shiba-primary) 0%, var(--shiba-light-2) 100%);
  border-radius: 50% 50% 45% 45%;
  margin: 0 auto;
  box-shadow: 0 4px 10px var(--shiba-shadow);
}

/* Ears */
.ear {
  position: absolute;
  width: 25px;
  height: 35px;
  background: linear-gradient(135deg, var(--shiba-primary) 0%, var(--shiba-light-1) 100%);
  border-radius: 50% 50% 0 0;
  animation: earWiggle 2s ease-in-out infinite;
}

.ear-left {
  top: -10px;
  left: 5px;
  transform: rotate(-25deg);
}

.ear-right {
  top: -10px;
  right: 5px;
  transform: rotate(25deg);
}

@keyframes earWiggle {
  0%, 100% {
    transform: rotate(-25deg);
  }
  50% {
    transform: rotate(-30deg);
  }
}

.ear-right {
  animation: earWiggleRight 2s ease-in-out infinite;
}

@keyframes earWiggleRight {
  0%, 100% {
    transform: rotate(25deg);
  }
  50% {
    transform: rotate(30deg);
  }
}

/* Face */
.face {
  position: absolute;
  top: 20px;
  left: 50%;
  transform: translateX(-50%);
  width: 60px;
}

/* Eyes */
.eye {
  position: absolute;
  width: 12px;
  height: 12px;
  background: var(--shiba-text);
  border-radius: 50%;
  top: 15px;
  animation: blink 3s infinite;
}

.eye-left {
  left: 10px;
}

.eye-right {
  right: 10px;
}

@keyframes blink {
  0%, 90%, 100% {
    transform: scaleY(1);
  }
  95% {
    transform: scaleY(0.1);
  }
}

.pupil {
  position: absolute;
  width: 6px;
  height: 6px;
  background: white;
  border-radius: 50%;
  top: 2px;
  left: 2px;
  animation: eyeMove 2s ease-in-out infinite;
}

@keyframes eyeMove {
  0%, 100% {
    transform: translate(0, 0);
  }
  25% {
    transform: translate(2px, 0);
  }
  75% {
    transform: translate(-2px, 0);
  }
}

/* Nose */
.nose {
  position: absolute;
  width: 8px;
  height: 6px;
  background: var(--shiba-text);
  border-radius: 50%;
  top: 32px;
  left: 50%;
  transform: translateX(-50%);
}

/* Mouth */
.mouth {
  position: absolute;
  width: 20px;
  height: 10px;
  border: 2px solid var(--shiba-text);
  border-top: none;
  border-radius: 0 0 20px 20px;
  top: 35px;
  left: 50%;
  transform: translateX(-50%);
}

/* Body */
.shiba-body {
  position: relative;
  width: 70px;
  height: 50px;
  background: linear-gradient(135deg, var(--shiba-light-1) 0%, var(--shiba-light-3) 100%);
  border-radius: 40% 40% 30% 30%;
  margin: -10px auto 0;
  box-shadow: 0 4px 10px var(--shiba-shadow);
}

/* Tail */
.tail {
  position: absolute;
  width: 30px;
  height: 30px;
  background: linear-gradient(135deg, var(--shiba-primary) 0%, var(--shiba-light-2) 100%);
  border-radius: 50%;
  top: -5px;
  right: -20px;
  transform-origin: left center;
  animation: tailWag 0.5s ease-in-out infinite;
}

@keyframes tailWag {
  0%, 100% {
    transform: rotate(10deg);
  }
  50% {
    transform: rotate(-10deg);
  }
}

/* Loading Text */
.loading-text {
  font-size: 20px;
  font-weight: bold;
  color: var(--shiba-primary);
  margin-bottom: 20px;
}

.loading-text span {
  display: inline-block;
  animation: textBounce 1s ease-in-out infinite;
}

@keyframes textBounce {
  0%, 100% {
    transform: translateY(0);
  }
  50% {
    transform: translateY(-5px);
  }
}

/* Paw Prints */
.paw-prints {
  display: flex;
  justify-content: center;
  gap: 15px;
}

.paw {
  font-size: 24px;
  display: inline-block;
  animation: pawFloat 1s ease-in-out infinite;
  opacity: 0.6;
}

.paw:nth-child(1) {
  animation-delay: 0s;
}

.paw:nth-child(2) {
  animation-delay: 0.2s;
}

.paw:nth-child(3) {
  animation-delay: 0.4s;
}

@keyframes pawFloat {
  0%, 100% {
    transform: translateY(0);
    opacity: 0.6;
  }
  50% {
    transform: translateY(-10px);
    opacity: 1;
  }
}
</style>
