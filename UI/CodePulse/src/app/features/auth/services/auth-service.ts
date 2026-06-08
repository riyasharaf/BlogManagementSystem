import { inject, Injectable, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { LoginResponse, UserResponse } from '../models/auth.model';
import { HttpClient, httpResource, HttpResourceRef, HttpResourceRequest } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root',
})
export class AuthService {

  http = inject(HttpClient);
user = signal<UserResponse | null | undefined>(undefined);
  router = inject(Router);
  
  login(email: string ,  password: string): Observable<LoginResponse>{
  return  this.http.post<LoginResponse>(`${environment.apiBaseUrl}/api/Auth/Login` , {
    email: email,
    password: password
   },{
    withCredentials: true
   }).pipe(
    tap((userRes) => this.setUser(userRes)))
   

  }

authChecked = signal(false);

loadUser() {
  this.http.get<UserResponse>(
    `${environment.apiBaseUrl}/api/auth/me`,
    {
      withCredentials: true
    }
  ).subscribe({
    next: (user) => {
      this.setUser(user);
    },
    error: () => {
      this.setUser(null);
    }
  });
}
  logout(){
    //Api Auth/Logout
    this.http.post<void>(`${environment.apiBaseUrl}/api/auth/logout`, {} , {
      withCredentials: true
    }).subscribe({
      next: () => {
        //clear out user signal
        this.setUser(null);
        this.router.navigate(['/']);

      }
    });
  }

  setUser(updatedUser: UserResponse | null){
    if(updatedUser){
 this.user.set({
      email: updatedUser.email,
      roles: updatedUser.roles.map(r => r.toLowerCase())
    })
    }else{
      this.user.set(null);
    }

   

  }


  initializeAuth(): Promise<void> {

  return new Promise((resolve) => {

    this.http.get<UserResponse>(
      `${environment.apiBaseUrl}/api/auth/me`,
      {
        withCredentials: true
      }
    ).subscribe({
      next: (user) => {
        this.setUser(user);
        resolve();
      },
      error: () => {
        this.setUser(null);
        resolve();
      }
    });

  });
}
}
