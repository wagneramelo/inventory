export interface AuthResponse {
  token: string;
  name: string;
  email: string;
  userId: string;
}

export interface InventoryItem {
  id: string;
  name: string;
  description: string;
  quantity: number;
  price: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreateItemRequest {
  name: string;
  description: string;
  quantity: number;
  price: number;
}

export type UpdateItemRequest = CreateItemRequest;
