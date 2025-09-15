import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MaterialModule } from '../../material.module';
import { AuthService } from '../../services/auth.service';
import { LoginDto, RegisterDto } from '../../models/auth';

@Component({
  selector: 'app-auth-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule, MaterialModule],
  templateUrl: './auth-dialog.html',
  styleUrls: ['./auth-dialog.css']
})
export class AuthDialogComponent {
  public activeTab: 'login' | 'register';
  public loginModel: LoginDto = { usernameOrEmail: '', password: '' };
  public signupModel: RegisterDto = { username: '', email: '', password: '', fName: '', lName: '' };
  public errorMessage = '';

  constructor(
    private authService: AuthService,
    private router: Router,
    public dialogRef: MatDialogRef<AuthDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { selectedTab: 'login' | 'register' }
  ) {
    this.activeTab = data.selectedTab;
  }

  setActiveTab(tab: 'login' | 'register'): void {
    this.activeTab = tab;
    this.errorMessage = ''; // Clear errors on tab switch
  }

  onLoginSubmit(): void {
    this.errorMessage = '';
    this.authService.login(this.loginModel).subscribe({
      next: () => { this.dialogRef.close(true); this.router.navigate(['/dashboard']); },
      error: (err) => { this.errorMessage = 'Invalid username, email, or password.'; }
    });
  }

  onSignupSubmit(): void {
    this.errorMessage = '';
    this.authService.register(this.signupModel).subscribe({
      next: () => {
        this.authService.login({ usernameOrEmail: this.signupModel.username, password: this.signupModel.password })
          .subscribe({ next: () => { this.dialogRef.close(true); this.router.navigate(['/dashboard']); } });
      },
      error: (err) => { this.errorMessage = 'Username or email may already be taken.'; }
    });
  }
}
