import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
   userDetails = {
    username: "",
    password: "",
    role:""
  }
  route = inject(Router)

  handleSubmit() {
    console.log(this.userDetails);
    localStorage.setItem("token", "ggdgasdvas");
    localStorage.setItem("role", this.userDetails.role);

    if (this.userDetails.role.includes('employee')) {
      setTimeout(() => {
        this.route.navigate(["/dashboard"])
      }, 300);
    }
  }
}
