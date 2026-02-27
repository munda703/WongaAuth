import api from "@/lib/axios";
import type { RegisterDTO, LoginDTO } from "../types";

export const registerUser = async (data: RegisterDTO) => {
  const response = await api.post("/auth/register", data);
  return response.data;
};

export const loginUser = async (data: LoginDTO) => {
  const response = await api.post("/auth/login", data);
  return response.data;
};

export const getMyDetails = async () => {
  const response = await api.get("/users/myDetails");
  return response.data;
};
