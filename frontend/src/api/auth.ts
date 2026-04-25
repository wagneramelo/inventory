import type { AuthResponse } from '@/types';
import client from './client';

export const register = (name: string, email: string, password: string) =>
  client.post<AuthResponse>('/auth/register', { name, email, password });

export const login = (email: string, password: string) =>
  client.post<AuthResponse>('/auth/login', { email, password });
