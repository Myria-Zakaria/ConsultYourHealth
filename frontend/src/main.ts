import { createApp } from "vue";
import App from "./App.vue";
import router from "././router/router.ts";
import "./style.css";
import {createPinia} from "pinia";
import piniaPluginPersistedstate from 'pinia-plugin-persistedstate'

const pinia = createPinia();
pinia.use(piniaPluginPersistedstate)
createApp(App)
  .use(router)
  .use(pinia)
  .mount("#app");