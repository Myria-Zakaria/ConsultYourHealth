import api from "../axios";

export const AccountService = {
  login(credentials: { login: string; mdp: string }) {
    return api.post("/login", {
      login: credentials.login,
      mdp: credentials.mdp,
    });
  },
};