let fullname = document.getElementById("fullname");
        let username = document.getElementById("username");
        let phoneno = document.getElementById("phNo");
        let address = document.getElementById("address");
        let password = document.getElementById("password");
        let confirmpassword = document.getElementById("Confirm");
        let email = document.getElementById("email");
        let dob = document.getElementById("dob");

        // Gender
        // Gender
        let gender = document.getElementsByName("gender");

        // Skills
        let skills = document.getElementsByName("skills");

        // State
        let state = document.getElementById("state");

        // Course
        let course = document.getElementById("course");

        // Qualification
        let qualification = document.getElementById("qualification");
        function getforminfo(e) {
            e.preventDefault()
            console.log(fullname.value);
            console.log(password.value);
            console.log(username.value);
            console.log(address.value);
            console.log(confirmpassword.value);
            console.log(email.value);
            console.log(dob.value);
            console.log(state.value);
            console.log(course.value);
            console.log(qualification.value);
            localStorage.setItem("fullname", fullname.value.trim())
            localStorage.setItem("username", username.value)
            localStorage.setItem("address", address.value)
            localStorage.setItem("confirmpassword", confirmpassword.value)
            localStorage.setItem("email", email.value)
            localStorage.setItem("dob", dob.value)
            localStorage.setItem("Password", password.value)
            // State
            localStorage.setItem("state", state.value);

            // Course
            localStorage.setItem("course", course.value);

            // Qualification
            localStorage.setItem("qualification", qualification.value);
            //gender
            gender.forEach((input) => {
                if (input.checked) {
                    console.log(input.value);
                    localStorage.setItem("Gender", input.value)

                }
            });
            //skills
            skills.forEach((input) => {
                if (input.checked) {
                    console.log(input.value);
                    localStorage.setItem("Skills", input.value)
                }

            });
            if (password.value!=confirmpassword.value){
                alert("password does not match");
                return 
            }
            alert("passwords matched")
            alert("Registration successfull")
        }