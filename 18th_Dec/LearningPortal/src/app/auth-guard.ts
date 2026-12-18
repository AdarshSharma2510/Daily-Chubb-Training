import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn : 'root'
})

export class AuthGuard{
  isLoggedIn = signal(false);

  login(username : string, password : string) : boolean{
    if (username === 'admin' && password === 'admin') {
      this.isLoggedIn.set(true);
      return true;
    }
    return false;
  }

  logout(){
    this.isLoggedIn.set(false);
  }
}