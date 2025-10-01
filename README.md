# E-Commerce Session Management Application

A modern ASP.NET Core MVC e-commerce application that demonstrates session management for shopping cart functionality. This project showcases how to implement a complete shopping experience with product catalog, detailed product views, and persistent cart management using ASP.NET Core sessions.

## 🚀 Features

- **Product Catalog**: Browse through a collection of electronics products
- **Product Details**: View detailed information about each product including images, descriptions, and pricing
- **Shopping Cart**: Add products to cart with session-based persistence
- **Cart Management**: View, update, and remove items from your shopping cart
- **Session Management**: Secure session handling with configurable timeouts
- **Responsive Design**: Modern UI built with Bootstrap for mobile and desktop compatibility

## 🛠️ Technology Stack

- **.NET 9.0** - Latest .NET framework
- **ASP.NET Core MVC** - Web application framework
- **C#** - Programming language
- **Bootstrap 5** - Frontend CSS framework
- **jQuery** - JavaScript library for enhanced user interactions
- **Session State** - Server-side session management

## 📸 Screenshots

The application includes several screenshots demonstrating its functionality:

- **Product Details Page** (`01-Products-Detail.png`) - Shows individual product information with add to cart functionality
- **Product Catalog** (`02-Product-Catalog.png`) - Displays the main product listing page
- **Payment/Cart Page** (`03-Payment.png`) - Shows the shopping cart and checkout interface

*All screenshots are located in the `Images/ScreenShots/` directory*

## 🏗️ Project Structure

```
ECommerenceSession/
├── Controllers/           # MVC Controllers
│   ├── CartController.cs  # Shopping cart operations
│   ├── HomeController.cs  # Home page controller
│   └── ProductController.cs # Product management
├── Models/               # Data models
│   ├── CartItem.cs       # Shopping cart item model
│   ├── Product.cs        # Product model
│   └── ErrorViewModel.cs # Error handling model
├── Services/             # Business logic
│   └── ProductServices.cs # Product data service
├── Helpers/              # Utility classes
│   └── SessionExtensions.cs # Session management helpers
├── Views/                # Razor views
│   ├── Cart/             # Cart-related views
│   ├── Home/             # Home page views
│   ├── Product/          # Product views
│   └── Shared/           # Shared layout and components
├── wwwroot/              # Static files
│   ├── css/              # Custom stylesheets
│   ├── js/               # JavaScript files
│   └── lib/              # Third-party libraries
└── Images/               # Application screenshots
    └── ScreenShots/      # UI screenshots
```

## 🚀 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio 2022 or VS Code
- Git

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd ECommerenceSession
   ```

2. **Navigate to the project directory**
   ```bash
   cd ECommerenceSession
   ```

3. **Restore dependencies**
   ```bash
   dotnet restore
   ```

4. **Build the project**
   ```bash
   dotnet build
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Open your browser** and navigate to `https://localhost:5001` or `http://localhost:5000`

## 🔧 Configuration

The application uses session management with the following configuration:

- **Session Timeout**: 30 minutes
- **Cookie Name**: `ECommerceSession.Session`
- **Security**: HTTP-only, essential, and secure cookies
- **HTTPS**: Enforced in production

## 📋 Available Products

The application comes with a pre-configured set of sample products:

1. **Laptop** - High performance laptop with 16GB RAM and 512GB SSD (₺90,000)
2. **Smartphone** - Latest model smartphone with OLED display (₺35,000)
3. **Headphones** - Noise-cancelling over-ear headphones (₺7,000)
4. **Wireless Mouse** - Ergonomic wireless mouse with adjustable DPI (₺1,500)

## 🛒 How to Use

1. **Browse Products**: Visit the home page to see all available products
2. **View Details**: Click on any product to see detailed information
3. **Add to Cart**: Use the "Add to Cart" button to add items to your shopping cart
4. **Manage Cart**: Visit the cart page to view, update, or remove items
5. **Session Persistence**: Your cart will persist across browser sessions until timeout

## 🔒 Security Features

- Secure session cookie configuration
- HTTPS redirection in production
- HTTP-only cookies to prevent XSS attacks
- Essential cookie flag for GDPR compliance

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

**MIT License** - Bu proje MIT lisansı altında lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakın.

## 👨‍💻 Author

Created with ❤️ using ASP.NET Core MVC

## 📞 Support

If you have any questions or suggestions, please feel free to open an issue or contact the development team.

---

**Note**: This is a demonstration project showcasing ASP.NET Core session management in an e-commerce context. For production use, consider implementing additional features like user authentication, database persistence, payment processing, and enhanced security measures.
