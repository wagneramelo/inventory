import type { CreateItemRequest, InventoryItem, UpdateItemRequest } from '@/types';
import client from './client';

export const getItems = () =>
  client.get<InventoryItem[]>('/inventory');

export const getItem = (id: string) =>
  client.get<InventoryItem>(`/inventory/${id}`);

export const createItem = (data: CreateItemRequest) =>
  client.post<InventoryItem>('/inventory', data);

export const updateItem = (id: string, data: UpdateItemRequest) =>
  client.put<InventoryItem>(`/inventory/${id}`, data);

export const deleteItem = (id: string) =>
  client.delete(`/inventory/${id}`);
