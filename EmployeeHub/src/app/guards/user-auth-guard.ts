import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

export const userAuthGuard: CanActivateFn = (route, state) => {
  const navigationpuropse=inject(Router);
  const allowedRoles = route.data['role'] as string[]
  const token=localStorage.getItem("token");
  const role=localStorage.getItem("role");
  console.log(allowedRoles);

  if (!token){
    return navigationpuropse.createUrlTree(["/login"])
  }
  if(role &&allowedRoles.includes(role)){
    return true;
  }
  return navigationpuropse.createUrlTree(['/unauthorized'])
};
