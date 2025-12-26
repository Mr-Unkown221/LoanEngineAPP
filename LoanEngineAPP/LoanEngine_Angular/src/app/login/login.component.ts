import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {

  loginData = {
    username: '',
    password: ''
  };

  errorMessage = '';

  constructor(
    private http: HttpClient,
    private router: Router
  ) { }

  login() {
    console.log('Attempting login with', this.loginData);

    this.http.post<any>(
      'https://localhost:7138/api/Auth/Login',
      this.loginData
    ).subscribe({
      next: (res) => {

       
        localStorage.setItem('token', res.token);
        localStorage.setItem('role', res.role);

        console.log('Login success, role =', res.role);

        
        switch (res.role) {

          case 'Admin':
          case 'LoanOfficer':
            this.router.navigate(['/loan-products']);
            break;

          case 'Compliance':
            this.router.navigate(['/customers']);
            break;

          case 'Customer':
            this.router.navigate(['/apply-loan']);
            break;

          default:
     
            this.router.navigate(['/loan-products']);
            break;
        }
      },

      error: () => {
        this.errorMessage = 'Invalid username or password';
      }
    });
  }
}
