let name1 = document.getElementById("name");
        let password = document.getElementById("password");
        function getforminfo(e) {
            e.preventDefault();

            let storedname = localStorage.getItem("fullname");
            let storedpassword = localStorage.getItem("Password");

            console.log("Stored Name:", storedname);
            console.log("Stored Password:", storedpassword);

            if (storedname === null || storedpassword === null) {
                alert("Please Register First!");
                return;
            }
            if (
                name1.value.trim() === storedname &&
                password.value === storedpassword
            ) {
                alert("Login Successful!");
                window.location.href = "home.html";
            }
            else {
                alert("Invalid Details!");
            }
        }
        