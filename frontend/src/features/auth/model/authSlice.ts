import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { User } from '../../../shared/api/types';

export interface AuthState {
  user: User | null;
  accessToken: string | null;
  isAuthenticated: boolean;
  isInitialised: boolean;
}

const storedToken = localStorage.getItem('safartj_token');

const authSlice = createSlice({
  name: 'auth',
  initialState: {
    user: null,
    accessToken: storedToken || null,
    isAuthenticated: !!storedToken,
    isInitialised: false,
  } as AuthState,
  reducers: {
    setCredentials(state, action: PayloadAction<{ user: User; accessToken: string }>) {
      const { user, accessToken } = action.payload;
      state.user = user;
      state.accessToken = accessToken;
      state.isAuthenticated = true;
      state.isInitialised = true;
      localStorage.setItem('safartj_token', accessToken);
    },
    setUser(state, action: PayloadAction<User>) {
      state.user = action.payload;
      state.isInitialised = true;
    },
    setInitialised(state) {
      state.isInitialised = true;
    },
    logout(state) {
      state.user = null;
      state.accessToken = null;
      state.isAuthenticated = false;
      state.isInitialised = true;
      localStorage.removeItem('safartj_token');
    },
  },
});

export const { setCredentials, setUser, setInitialised, logout } = authSlice.actions;
export const authReducer = authSlice.reducer;
