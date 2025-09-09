// MongoDB initialization script for tenant1
db = db.getSiblingDB('tenant1_db');

// Drop existing documents collection if it exists
db.documents.drop();

// Insert seed data
db.documents.insertMany([
  { "name": "Tenant-1 User Manual v2.0" },
  { "name": "Tenant-1 Technical Specification" },
  { "name": "Tenant-1 Installation Guide" },
  { "name": "Tenant-1 API Documentation" },
  { "name": "Tenant-1 Troubleshooting Guide" },
  { "name": "Tenant-1 Release Notes v1.0" },
  { "name": "Tenant-1 Database Schema" },
  { "name": "Tenant-1 Security Policy" },
  { "name": "Tenant-1 Performance Report" },
  { "name": "Tenant-1 Meeting Minutes - Q4 Planning" },
  { "name": "Tenant-1 Project Roadmap" },
  { "name": "Tenant-1 Code Review Checklist" },
  { "name": "Tenant-1 Deployment Instructions" },
  { "name": "Tenant-1 System Requirements" },
  { "name": "Tenant-1 Backup Procedures" }
]);

print("Tenant1 seed data loaded successfully");