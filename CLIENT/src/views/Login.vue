<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { useMqttStore } from '../stores/mqtt';

const clientId = ref<string>('');
const pinDigits = ref(Array<string>(6).fill(''));
const pinGroup = ref<HTMLElement | null>(null);
const mqttStore = useMqttStore();
const router = useRouter();
const isSigningIn = ref(false);
const loginError = ref('');

function focusPinDigit(index: number) {
    pinGroup.value?.querySelectorAll('input')[index]?.focus();
}

function enterPinDigits(index: number, value: string) {
    const digits = value.replace(/[^0-9]/g, '');
    if (!digits) return;

    const start = digits.length === pinDigits.value.length ? 0 : index;
    const entered = digits.slice(0, pinDigits.value.length - start);
    pinDigits.value.splice(start, entered.length, ...entered);
    focusPinDigit(Math.min(start + entered.length, pinDigits.value.length - 1));
}

function onPinInput(index: number, event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.value === '') {
        pinDigits.value[index] = '';
    } else {
        enterPinDigits(index, input.value);
    }
    input.value = pinDigits.value[index] ?? '';
}

function onPinBackspace(index: number, event: KeyboardEvent) {
    if (pinDigits.value[index] || index === 0) return;

    event.preventDefault();
    pinDigits.value[index - 1] = '';
    focusPinDigit(index - 1);
}

function selectPinDigit(event: FocusEvent) {
    (event.target as HTMLInputElement).select();
}

async function login() {
    if (isSigningIn.value) return;

    isSigningIn.value = true;
    loginError.value = '';
    try {
        await mqttStore.connect(clientId.value, pinDigits.value.join(''));
        await mqttStore.subscribeToTopics();
        await mqttStore.register();
        await router.replace('/');
    } catch (error) {
        loginError.value = `MQTT sign-in failed. ${error instanceof Error ? error.message : String(error)}`;
    } finally {
        isSigningIn.value = false;
    }
}
</script>

<template>
    <section aria-labelledby="meter-login-title"
        class="w-full rounded-2xl border border-panel-edge bg-panel p-5 shadow-xl shadow-black/20 sm:p-8">
        <h2 id="meter-login-title" class="text-2xl font-bold tracking-tight sm:text-3xl">Meter Login</h2>
        <p class="mt-2 text-sm text-muted sm:text-base">
            Enter your meter ID and 6-digit PIN to continue.
        </p>

        <form class="mt-5 flex flex-col gap-5" :inert="isSigningIn" @submit.prevent="login">
            <div>
                <label for="meter-id" class="mb-2 block text-sm font-semibold">Meter ID</label>
                <input id="meter-id" v-model.trim="clientId" name="meter-id" type="text"
                    placeholder="Enter your meter ID" required class="login-input w-full px-4 py-2.5" />
            </div>

            <fieldset class="min-w-0">
                <legend class="mb-2 text-sm font-semibold">6-Digit PIN</legend>
                <div ref="pinGroup" class="mx-auto grid max-w-[21.5rem] grid-cols-6 gap-2 sm:gap-3">
                    <input v-for="(digit, index) in pinDigits" :key="index" :value="digit" type="text"
                        inputmode="numeric" :autocomplete="index === 0 ? 'one-time-code' : 'off'"
                        :aria-label="`Digit ${index + 1} of ${pinDigits.length}`" placeholder="•" required
                        class="login-input aspect-square w-full min-w-0 text-center text-lg font-semibold"
                        @focus="selectPinDigit" @input="onPinInput(index, $event)"
                        @paste.prevent="enterPinDigits(index, $event.clipboardData?.getData('text') ?? '')"
                        @keydown.backspace="onPinBackspace(index, $event)" />
                </div>
            </fieldset>

            <p v-if="loginError" role="alert" class="text-sm text-red-300">{{ loginError }}</p>

            <button type="submit" :disabled="isSigningIn"
                class="mt-1 flex w-full items-center justify-center gap-3 rounded-xl bg-violet-700 px-4 py-3 font-semibold text-white transition-colors hover:bg-violet-600 active:bg-violet-800 focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-violet-400">
                {{ isSigningIn ? 'Signing in…' : 'Sign In' }}
                <span aria-hidden="true" class="text-xl leading-none">→</span>
            </button>
        </form>
    </section>

    <Teleport to="body">
        <div v-if="isSigningIn" class="fixed inset-0 z-50 grid place-items-center bg-app/80 px-4">
            <div role="status"
                class="flex items-center gap-3 rounded-xl border border-panel-edge bg-panel px-6 py-4 font-semibold text-app-text shadow-xl">
                <span aria-hidden="true"
                    class="size-5 rounded-full border-2 border-violet-300 border-r-transparent motion-safe:animate-spin" />
                Connecting to the meter…
            </div>
        </div>
    </Teleport>
</template>

<style scoped>
.login-input {
    border: 1px solid #625b80;
    border-radius: 0.75rem;
    background: #2c2848;
    color: inherit;
}

.login-input::placeholder {
    color: #b7aed3;
}

.login-input:focus {
    border-color: #b99aff;
    outline: 2px solid #b99aff;
    outline-offset: 1px;
}
</style>
