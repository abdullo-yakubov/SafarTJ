import { configureStore, createSlice, PayloadAction } from '@reduxjs/toolkit';
import { authReducer } from '../features/auth/model/authSlice';

// ─── UI Slice ─────────────────────────────────────────────────────────────────

interface UiState {
  language: string;
}

const uiSlice = createSlice({
  name: 'ui',
  initialState: {
    language: localStorage.getItem('safartj_lang') || 'ru',
  } as UiState,
  reducers: {
    setLanguage(state, action: PayloadAction<string>) {
      state.language = action.payload;
      localStorage.setItem('safartj_lang', action.payload);
    },
  },
});

export const { setLanguage } = uiSlice.actions;

// ─── Store ────────────────────────────────────────────────────────────────────

export const store = configureStore({
  reducer: {
    auth: authReducer,
    ui: uiSlice.reducer,
  },
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;

export default store;
