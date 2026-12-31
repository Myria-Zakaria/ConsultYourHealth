import { defineStore } from "pinia";
import { AccountService } from "../api/services/account.service";
import type { Login } from "../Types/Login";
import axios
 from "axios";
import api from "../api/axios";

export const useUserStore = defineStore("UserStore", {
  state: () => ({
    user: null as Login | null,
    role: localStorage.getItem("role") || null,
    token: localStorage.getItem("token") || "",
    isConnected: !!localStorage.getItem("token"),
  }),

 actions: {

async userlogged() {
  const token = localStorage.getItem("token");
  if (!token) return;

  try {
    const response = await api.get("/api/me", {
      headers: { Authorization: `Bearer ${token}` },
    });

    this.user = response.data;
    this.role = response.data.role;
     this.isConnected = true;

  }catch (err) {
    if (axios.isAxiosError(err) && err.response?.status === 401) {
      this.isConnected = false;
      this.role = null;
      localStorage.removeItem("token");
      localStorage.removeItem("role");
    }
  }
},

  async connexion(credentials: { login: string; mdp: string }) {
    const response = await AccountService.login(credentials);

    this.token = response.data.token;
    this.role = response.data.user.role;
    this.user = response.data.user;
    this.isConnected = true;
    localStorage.setItem("token", response.data.token);
    localStorage.setItem("role", response.data.user.role);
  },


async logout() {
    this.user = null;
    this.role = null;
    this.token = "";
    this.isConnected = false;
    localStorage.removeItem("token");
    localStorage.removeItem("role");
  }

}


});