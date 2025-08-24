'use client';
import { useState, useEffect } from 'react';
import { Gamepad2, Users, Brain, Target, TrendingUp } from 'lucide-react';

interface DashboardData {
  playerId: string;
  connectedPlatforms: string[];
  latestInsights: any;
  totalSnapshots: number;
  lastUpdated: string;
}

export default function Dashboard() {
  const [data, setData] = useState<DashboardData | null>(null);
  const [loading, setLoading] = useState(true);
  const [playerId, setPlayerId] = useState<string>('');

  const API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000';

  useEffect(() => {
    // Get playerId from localStorage or generate new
    const storedId = localStorage.getItem('playerId');
    if (storedId) {
      setPlayerId(storedId);
      fetchDashboardData(storedId);
    } else {
      setLoading(false);
    }
  }, []);

  const fetchDashboardData = async (id: string) => {
    try {
      const response = await fetch(`${API_URL}/api/analytics/dashboard/${id}`);
      if (response.ok) {
        const data = await response.json();
        setData(data);
      }
    } catch (error) {
      console.error('Failed to fetch dashboard data:', error);
    } finally {
      setLoading(false);
    }
  };

  const connectPlatform = async (platform: string) => {
    try {
      const response = await fetch(`${API_URL}/api/analytics/platforms/${platform}/authenticate`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ parentEmail: 'parent@example.com' })
      });
      
      if (response.ok) {
        const result = await response.json();
        localStorage.setItem('playerId', result.playerId);
        setPlayerId(result.playerId);
        await fetchDashboardData(result.playerId);
      }
    } catch (error) {
      console.error(`Failed to connect ${platform}:`, error);
    }
  };

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-indigo-600 mx-auto"></div>
          <p className="mt-4 text-gray-600">Loading dashboard...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <header className="mb-8">
          <h1 className="text-3xl font-bold text-gray-900 flex items-center gap-3">
            <Gamepad2 className="h-8 w-8 text-indigo-600" />
            Gaming Insights Dashboard
          </h1>
          {playerId && (
            <p className="text-sm text-gray-500 mt-2">Player ID: {playerId}</p>
          )}
        </header>

        {!playerId ? (
          <div className="bg-white rounded-lg shadow p-8 text-center">
            <h2 className="text-xl font-semibold mb-6">Connect Your Gaming Platform</h2>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <button
                onClick={() => connectPlatform('gamecenter')}
                className="p-6 border-2 border-gray-200 rounded-lg hover:border-indigo-600 transition-colors"
              >
                <div className="text-4xl mb-2">🎮</div>
                <div className="font-medium">GameCenter</div>
                <div className="text-sm text-gray-500">iOS/macOS</div>
              </button>
              
              <button
                onClick={() => connectPlatform('xbox')}
                className="p-6 border-2 border-gray-200 rounded-lg hover:border-green-600 transition-colors"
              >
                <div className="text-4xl mb-2">🎯</div>
                <div className="font-medium">Xbox Live</div>
                <div className="text-sm text-gray-500">Microsoft</div>
              </button>
              
              <button
                onClick={() => connectPlatform('steam')}
                className="p-6 border-2 border-gray-200 rounded-lg hover:border-gray-800 transition-colors"
              >
                <div className="text-4xl mb-2">♨️</div>
                <div className="font-medium">Steam</div>
                <div className="text-sm text-gray-500">PC Gaming</div>
              </button>
            </div>
          </div>
        ) : (
          <>
            {/* Stats Grid */}
            <div className="grid grid-cols-1 md:grid-cols-4 gap-6 mb-8">
              <div className="bg-white rounded-lg shadow p-6">
                <div className="flex items-center justify-between">
                  <div>
                    <p className="text-sm text-gray-600">Connected Platforms</p>
                    <p className="text-2xl font-bold">{data?.connectedPlatforms.length || 0}</p>
                  </div>
                  <Gamepad2 className="h-8 w-8 text-indigo-600" />
                </div>
              </div>
              
              <div className="bg-white rounded-lg shadow p-6">
                <div className="flex items-center justify-between">
                  <div>
                    <p className="text-sm text-gray-600">Data Points</p>
                    <p className="text-2xl font-bold">{data?.totalSnapshots || 0}</p>
                  </div>
                  <TrendingUp className="h-8 w-8 text-green-600" />
                </div>
              </div>
              
              <div className="bg-white rounded-lg shadow p-6">
                <div className="flex items-center justify-between">
                  <div>
                    <p className="text-sm text-gray-600">Learning Style</p>
                    <p className="text-lg font-bold">{data?.latestInsights?.dominantStyle || 'Analyzing...'}</p>
                  </div>
                  <Brain className="h-8 w-8 text-purple-600" />
                </div>
              </div>
              
              <div className="bg-white rounded-lg shadow p-6">
                <div className="flex items-center justify-between">
                  <div>
                    <p className="text-sm text-gray-600">Confidence</p>
                    <p className="text-2xl font-bold">
                      {data?.latestInsights?.confidenceScore 
                        ? `${(data.latestInsights.confidenceScore * 100).toFixed(0)}%`
                        : 'N/A'}
                    </p>
                  </div>
                  <Target className="h-8 w-8 text-blue-600" />
                </div>
              </div>
            </div>

            {/* Insights Panel */}
            <div className="bg-white rounded-lg shadow p-6">
              <h2 className="text-xl font-semibold mb-4">Latest Insights</h2>
              {data?.latestInsights ? (
                <div className="space-y-3">
                  <div className="p-4 bg-indigo-50 rounded-lg">
                    <p className="font-medium text-indigo-900">Primary Learning Style</p>
                    <p className="text-indigo-700">{data.latestInsights.dominantStyle}</p>
                  </div>
                  <div className="p-4 bg-gray-50 rounded-lg">
                    <p className="text-sm text-gray-600">
                      Last Updated: {new Date(data.lastUpdated).toLocaleDateString()}
                    </p>
                  </div>
                </div>
              ) : (
                <p className="text-gray-500">No insights generated yet. Connect a gaming platform to get started.</p>
              )}
            </div>
          </>
        )}
      </div>
    </div>
  );
}