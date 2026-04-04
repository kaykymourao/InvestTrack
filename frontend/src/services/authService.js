import api from "./api";

export async function loginUser(data){
    const response  = await api.post("/Auth/login", data);
    return response.data;
}

export async function registerUser(data){
    const response = await api.post("/Auth/register", data);
    return response.data;
}