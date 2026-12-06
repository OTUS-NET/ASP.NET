import { createSlice, type PayloadAction } from '@reduxjs/toolkit'

export interface User {
  name: string
  email: string
}

interface AuthState {
  currentUser: User | null
}

const initialState: AuthState = {
  currentUser: null,
}

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    signIn(state, action: PayloadAction<User>) {
      state.currentUser = action.payload
    },
    signOut(state) {
      state.currentUser = null
    },
  },
})

export const { signIn, signOut } = authSlice.actions
export default authSlice.reducer