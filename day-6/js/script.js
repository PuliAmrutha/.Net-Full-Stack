    let body = document.querySelector("body")
    fetch("https://dummyjson.com/products").then((response) => response.json()).then((data) => {
        data.products.map((product) => {
            let title = document.createElement("h1");
            let description = document.createElement('p');
            let rating = document.createElement("h3");
            let discountPercentage = document.createElement("h2");
            let price = document.createElement("h2");
            let category = document.createElement("h3")
            let brand = document.createElement("h3");
            let thumbnail = document.createElement("img");
            let container = document.createElement("div");
            title.textContent = product.title
            description.textContent = `Description:${product.description}`
            rating.textContent = `Ratings:${product.rating}`
            discountPercentage.textContent = `Discount: ${product.discountPercentage}`
            price.textContent = `Price: ${product.price}`
            category.textContent = ` Category:${product.category}`
            brand.textContent = `Brand:${product.brand}`
            thumbnail.src = product.thumbnail
            body.appendChild(container)
            container.appendChild(title)
            container.appendChild(description)
            container.appendChild(rating)
            container.appendChild(discountPercentage)
            container.appendChild(price)
            container.appendChild(category)
            container.appendChild(brand)
            container.appendChild(thumbnail)
        })
    }).catch((err) => console.log(err))