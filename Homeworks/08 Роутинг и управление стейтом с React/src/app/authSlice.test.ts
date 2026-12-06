import { describe, expect, it } from 'vitest'
import authReducer, { signIn, signOut } from './authSlice'

describe('auth reducer', () => {
  it('starts with no signed-in user', () => {
    expect(authReducer(undefined, { type: 'unknown' })).toEqual({ currentUser: null })
  })

  it('stores the signed-in user without storing credentials', () => {
    const user = { name: 'Алексей', email: 'alex@example.com' }

    expect(authReducer(undefined, signIn(user))).toEqual({ currentUser: user })
  })

  it('clears the current user on sign out', () => {
    const user = { name: 'Алексей', email: 'alex@example.com' }

    expect(authReducer({ currentUser: user }, signOut())).toEqual({ currentUser: null })
  })
})