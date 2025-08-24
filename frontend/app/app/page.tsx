'use client';

import { useState, useEffect } from 'react';
import { Gamepad2, TrendingUp, Users, Brain, Award, BarChart3, Settings, Menu, X } from 'lucide-react';
import axios from 'axios';

export default function Dashboard() {
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const [testData, setTestData] = useState<any>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Test API connection
    fetchTestData();
  }, []);

  const fetchTestData = async () => {
    try {
      const response = await axios.get(`${process.env.NEXT_PUBLIC_API_URL}/api/analytics/test`);
      setTestData(response.data);
      setLoading(false);
    } catch (error) {
      console.error('API Error:', error);
      setLoading(false);
    }
  };

  const connectPlatform = async (platform: string) => {
    try {
      const response = await axios.post(
        `${process.env.NEXT_PUBLIC_API_URL}/api/analytics/platforms/${platform}/authenticate`
      );
      console.log(`${platform} connection response:`, response.data);
      alert(`Connecting to ${platform}...`);
    } catch (error) {
      console.error(`Error connecting to ${platform}:`, error);
      alert(`Failed to connect to ${platform}`);
    }
  };

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="bg-white shadow-sm border-b sticky top-0 z-50">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center py-4">
            <div className="flex items-center space-x-4">
              <button
                onClick={() => setIsMenuOpen(!isMenuOpen)}
                className="md:hidden p-2 rounded-lg hover:bg-gray-100"
              >
                {isMenuOpen ? <X className="h-6 w-6" /> : <Menu className="h-6 w-6" />}
              </button>
              <div className="flex items-center space-x-2">
                <Gamepad2 className="h-8 w-8 text-indigo-600" />
                <span className="text-2xl font-bold text-gray-900">TheEducatedGamer</span>
              </div>
            </div>
            
            <nav className="hidden md:flex space-x-8">
              <a href="#" className="text-gray-700 hover:text-indigo-600 font-medium">Dashboard</a>
              <a href="#" className="text-gray-700 hover:text-indigo-600 font-medium">Games</a>
              <a href="#" className="text-gray-700 hover:text-indigo-600 font-medium">Insights</a>
              <a href="#" className="text-gray-700 hover:text-indigo-600 font-medium">Reports</a>
            </nav>

            <button className="flex items-center space-x-2 bg-indigo-600 text-white px-4 py-2 rounded-lg hover:bg-indigo-700 transition-colors">
              <Settings className="h-4 w-4" />
              <span>Settings</span>
            </button>
          </div>
        </div>
      </header>

      {/* Mobile Menu */}
      {isMenuOpen && (
        <div className="md:hidden bg-white border-b">
          <nav className="px-4 py-2 space-y-2">
            <a href="#" className="block py-2 text-gray-700 hover:text-indigo-600">Dashboard</a>
            <a href="#" className="block py-2 text-gray-700 hover:text-indigo-600">Games</a>
            <a href="#" className="block py-2 text-gray-700 hover:text-indigo-600">Insights</a>
            <a href="#" className="block py-2 text-gray-700 hover:text-indigo-600">Reports</a>
          </nav>
        </div>
      )}

      {/* Main Content */}
      <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* API Status */}
        <div className="mb-8 p-4 bg-white rounded-lg shadow">
          <h3 className="text-sm font-medium text-gray-500 mb-2">API Connection Status</h3>
          {loading ? (
            <p className="text-gray-600">Connecting to API...</p>
          ) : testData ? (
            <div className="space-y-1">
              <p className="text-green-600 font-medium">✓ API Connected</p>
              <p className="text-xs text-gray-500">
                Message: {testData.message} | Player ID: {testData.playerId}
              </p>
            </div>
          ) : (
            <p className="text-red-600">✗ API Connection Failed</p>
          )}
        </div>

        {/* Platform Connections */}
        <div className="mb-8">
          <h2 className="text-2xl font-bold text-gray-900 mb-6">Connect Gaming Platforms</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
            {[
              { name: 'GameCenter', color: 'bg-gray-900', icon: '🎮' },
              { name: 'Steam', color: 'bg-blue-900', icon: '🎯' },
              { name: 'Xbox', color: 'bg-green-600', icon: '🎮' },
              { name: 'PlayStation', color: 'bg-blue-600', icon: '🎮' }
            ].map((platform) => (
              <button
                key={platform.name}
                onClick={() => connectPlatform(platform.name)}
                className={`${platform.color} text-white p-6 rounded-xl hover:opacity-90 transition-opacity flex flex-col items-center space-y-2`}
              >
                <span className="text-4xl">{platform.icon}</span>
                <span className="font-bold">{platform.name}</span>
                <span className="text-xs opacity-75">Click to connect</span>
              </button>
            ))}
          </div>
        </div>

        {/* Stats Grid */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
          <div className="bg-white p-6 rounded-xl shadow">
            <div className="flex items-center justify-between mb-4">
              <TrendingUp className="h-8 w-8 text-indigo-600" />
              <span className="text-2xl font-bold">0</span>
            </div>
            <h3 className="text-gray-600 text-sm">Games Analyzed</h3>
          </div>

          <div className="bg-white p-6 rounded-xl shadow">
            <div className="flex items-center justify-between mb-4">
              <Brain className="h-8 w-8 text-purple-600" />
              <span className="text-2xl font-bold">--</span>
            </div>
            <h3 className="text-gray-600 text-sm">Learning Style</h3>
          </div>

          <div className="bg-white p-6 rounded-xl shadow">
            <div className="flex items-center justify-between mb-4">
              <Award className="h-8 w-8 text-yellow-600" />
              <span className="text-2xl font-bold">--</span>
            </div>
            <h3 className="text-gray-600 text-sm">Educational Grade</h3>
          </div>

          <div className="bg-white p-6 rounded-xl shadow">
            <div className="flex items-center justify-between mb-4">
              <BarChart3 className="h-8 w-8 text-green-600" />
              <span className="text-2xl font-bold">0%</span>
            </div>
            <h3 className="text-gray-600 text-sm">Educational Value</h3>
          </div>
        </div>

        {/* Recent Activity */}
        <div className="bg-white rounded-xl shadow p-6">
          <h2 className="text-xl font-bold text-gray-900 mb-4">Recent Activity</h2>
          <div className="text-center py-12 text-gray-500">
            <Gamepad2 className="h-16 w-16 mx-auto mb-4 text-gray-300" />
            <p>No gaming data yet</p>
            <p className="text-sm mt-2">Connect a gaming platform to get started</p>
          </div>
        </div>
      </main>
    </div>
  );
}