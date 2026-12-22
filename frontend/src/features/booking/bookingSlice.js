import { createSlice } from '@reduxjs/toolkit';

const bookingSlice = createSlice({
  name: 'booking',
  initialState: {
    currentStep: 1,
    formData: {},
    holdExpiresAt: null,
    bookingId: null,
  },
  reducers: {
    setStep(state, action) {
      state.currentStep = action.payload;
    },
    setFormData(state, action) {
      state.formData = { ...state.formData, ...action.payload };
    },
    setBookingCreated(state, action) {
      state.bookingId = action.payload.bookingId;
      state.holdExpiresAt = action.payload.holdExpiresAt;
      state.currentStep = 3;
    },
    resetBooking(state) {
      state.currentStep = 1;
      state.formData = {};
      state.holdExpiresAt = null;
      state.bookingId = null;
    },
  },
});

export const { setStep, setFormData, setBookingCreated, resetBooking } = bookingSlice.actions;
export default bookingSlice.reducer;
