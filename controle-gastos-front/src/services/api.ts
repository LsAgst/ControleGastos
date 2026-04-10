import axios from "axios";
import { AxiosError } from "axios";

// URL base da API.
export const api = axios.create({
  baseURL: process.env.REACT_APP_API_URL ?? "https://localhost:7205/api"
});

export function getApiErrorMessage(error: unknown): string {
  const fallback = "Erro ao comunicar com a API.";

  if (error instanceof AxiosError) {
    const data = error.response?.data;

    // Erro em texto simples.
    if (typeof data === "string") {
      return data;
    }

    // Erro no formato { title: "..." }.
    if (
      data &&
      typeof data === "object" &&
      "title" in data &&
      typeof data.title === "string"
    ) {
      return data.title;
    }

    // Fallback: mensagem do Axios.
    if (error.message) {
      return error.message;
    }
  }

  return fallback;
}