import { useSelector } from 'react-redux';
import { User } from '../../api/types';

export function useAuth() {
  const { user, accessToken, isAuthenticated } = useSelector((state: any) => state.auth);
  const role = (user as User)?.role || null;
  return { user: user as User | null, accessToken: accessToken as string | null, isAuthenticated: isAuthenticated as boolean, role };
}
